namespace QuickCart.Api.Contracts;

/// <summary>The Me schema in api-spec/openapi.yaml.</summary>
public record MeResponse(Guid Id, string Name, string Email, string? ImageUrl, bool IsSeller);
