using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using QuickCart.Api.Domain;

namespace QuickCart.Api.Auth;

public static class AuthSetup
{
    /// <summary>
    /// Bearer-token auth: Clerk session tokens when Auth:Authority is set,
    /// otherwise development tokens signed with Auth:DevSigningKey. Fails at
    /// startup if neither is configured, or if dev tokens are configured
    /// outside Development/Testing.
    /// </summary>
    public static AuthSettings AddQuickCartAuth(this WebApplicationBuilder builder)
    {
        var settings = builder.Configuration.GetSection(AuthSettings.SectionName).Get<AuthSettings>() ?? new AuthSettings();

        if (!settings.UsesClerk && !settings.UsesDevTokens)
        {
            throw new InvalidOperationException("Set Auth:Authority (Clerk) or, for local development, Auth:DevSigningKey.");
        }

        if (settings.UsesDevTokens && !builder.Environment.IsDevelopment() && !builder.Environment.IsEnvironment("Testing"))
        {
            throw new InvalidOperationException("Development tokens (Auth:DevSigningKey) are only allowed in Development and Testing.");
        }

        if (settings.UsesDevTokens && Encoding.UTF8.GetByteCount(settings.DevSigningKey!) < 32)
        {
            throw new InvalidOperationException("Auth:DevSigningKey must be at least 32 bytes (HMAC-SHA256).");
        }

        if (settings.UsesClerk && settings.AuthorizedParties.Length == 0 && !builder.Environment.IsDevelopment())
        {
            // Without an azp check, a token Clerk issued for another app on the same instance would be accepted.
            throw new InvalidOperationException("Set Auth:AuthorizedParties (the frontend origins) when using Clerk outside Development.");
        }

        builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                // Keep claim names as they are in the token ("sub", not a long URI).
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    NameClaimType = TokenClaims.Name,
                    RoleClaimType = TokenClaims.Role,
                    // Clerk session tokens carry no audience; `azp` is checked below instead.
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.FromSeconds(30),
                };

                if (settings.UsesClerk)
                {
                    // Signing keys and issuer come from Clerk's OpenID configuration.
                    options.Authority = settings.Authority;
                    options.TokenValidationParameters.ValidIssuer = settings.Authority!.TrimEnd('/');
                }
                else
                {
                    options.TokenValidationParameters.ValidIssuer = DevTokenIssuer.Issuer;
                    options.TokenValidationParameters.IssuerSigningKey = DevTokenIssuer.KeyFrom(settings.DevSigningKey!);
                }

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        var principal = context.Principal!;
                        if (settings.AuthorizedParties.Length > 0)
                        {
                            var azp = principal.FindFirst("azp")?.Value;
                            if (azp is null || !settings.AuthorizedParties.Contains(azp, StringComparer.Ordinal))
                            {
                                context.Fail("Token was issued for a different application (azp).");
                                return Task.CompletedTask;
                            }
                        }

                        // The API needs these to create the local user (see docs for the Clerk session token template).
                        var subject = principal.FindFirst(TokenClaims.Subject)?.Value;
                        var email = principal.FindFirst(TokenClaims.Email)?.Value;
                        if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(email))
                        {
                            context.Fail("Token is missing the sub or email claim.");
                        }
                        else if (subject.Length > UserLimits.ExternalId || email.Length > UserLimits.Email)
                        {
                            context.Fail("Token sub or email claim is too long.");
                        }

                        return Task.CompletedTask;
                    },
                };
            });

        builder.Services.AddAuthorizationBuilder()
            .AddPolicy(Policies.Seller, policy => policy.RequireAuthenticatedUser().RequireClaim(TokenClaims.Role, TokenClaims.SellerRole));

        if (settings.UsesDevTokens)
        {
            builder.Services.AddSingleton(new DevTokenIssuer(settings.DevSigningKey!));
        }

        builder.Services.AddSingleton(settings);
        return settings;
    }
}
