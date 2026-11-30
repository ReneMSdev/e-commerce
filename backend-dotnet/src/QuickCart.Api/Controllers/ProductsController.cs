using Microsoft.AspNetCore.Mvc;
using QuickCart.Api.Contracts;
using QuickCart.Api.Domain;
using QuickCart.Api.Services;

namespace QuickCart.Api.Controllers;

/// <summary>Public product catalog (listProducts, getProduct in the spec).</summary>
[ApiController]
[Route("api/products")]
public class ProductsController(IProductService products) : ControllerBase
{
    /// <summary>Products, newest first. An unknown category is a 400.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> List(
        [FromQuery] string? category, CancellationToken cancellationToken)
    {
        Category? filter = null;
        if (Request.Query.TryGetValue("category", out var values))
        {
            // Exactly one value, and an exact enum name: no empty value, no
            // repeats, no numbers ("2") and no other casing.
            category = values.Count == 1 ? values[0] : null;
            if (string.IsNullOrEmpty(category)
                || !Enum.TryParse<Category>(category, ignoreCase: false, out var parsed)
                || !Enum.IsDefined(parsed)
                || !string.Equals(parsed.ToString(), category, StringComparison.Ordinal))
            {
                ModelState.AddModelError(nameof(category), $"'{values}' is not a valid category.");
                return ValidationProblem(ModelState);
            }

            filter = parsed;
        }

        return Ok(await products.ListAsync(filter, cancellationToken));
    }

    /// <summary>
    /// One product. The id is bound as a Guid without a route constraint, so a
    /// malformed id is a 400 (as the spec requires) rather than a 404.
    /// </summary>
    [HttpGet("{productId}")]
    public async Task<ActionResult<ProductResponse>> Get(Guid productId, CancellationToken cancellationToken)
    {
        var product = await products.GetAsync(productId, cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }
}
