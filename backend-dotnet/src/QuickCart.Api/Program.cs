using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using QuickCart.Api.Auth;
using QuickCart.Api.Data;
using QuickCart.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers(options =>
        // Validation error keys use the JSON (camelCase) names, as in the spec's examples.
        options.ModelMetadataDetailsProviders.Add(new Microsoft.AspNetCore.Mvc.ModelBinding.Metadata.SystemTextJsonValidationMetadataProvider()))
    .AddJsonOptions(options =>
    {
        // Enums as their names ("Earphone"), as the spec defines them.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
        // Numbers must be JSON numbers: ASP.NET's web defaults would also accept "2".
        options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict;
    });

// Errors as RFC 9457 problem details (application/problem+json).
builder.Services.AddProblemDetails();

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Connection string 'ConnectionStrings:Default' is not set.");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());

builder.AddQuickCartAuth();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ISellerService, SellerService>();
builder.Services.AddSingleton(builder.Configuration.GetSection(ProductSettings.SectionName).Get<ProductSettings>() ?? new ProductSettings());
builder.Services.AddSingleton(builder.Configuration.GetSection(CloudinarySettings.SectionName).Get<CloudinarySettings>() ?? new CloudinarySettings());
builder.Services.AddSingleton<ImageUrlPolicy>();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Local development and containers apply migrations at startup; deployed
// environments run them as a separate step.
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.Run();

/// <summary>Exposed for WebApplicationFactory in the test project.</summary>
public partial class Program;
