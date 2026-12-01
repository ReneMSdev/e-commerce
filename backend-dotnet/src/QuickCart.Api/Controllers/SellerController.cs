using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuickCart.Api.Auth;
using QuickCart.Api.Contracts;
using QuickCart.Api.Services;

namespace QuickCart.Api.Controllers;

/// <summary>Seller dashboard (listSellerProducts, createProduct, listSellerOrders, createUploadSignature). Sellers only.</summary>
[ApiController]
[Authorize(Policy = Policies.Seller)]
[Route("api/seller")]
public class SellerController(
    IUserService users,
    ISellerService seller,
    ImageUrlPolicy imageUrls,
    CloudinarySettings cloudinary,
    TimeProvider clock) : ControllerBase
{
    [HttpGet("products")]
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> ListProducts(CancellationToken cancellationToken)
    {
        var sellerId = await users.GetUserIdAsync(User, cancellationToken);
        return Ok(await seller.ListProductsAsync(sellerId, cancellationToken));
    }

    [HttpPost("products")]
    public async Task<ActionResult<ProductResponse>> CreateProduct(ProductInput input, CancellationToken cancellationToken)
    {
        for (var i = 0; i < input.Images!.Count; i++)
        {
            if (!imageUrls.IsAllowed(input.Images[i]))
            {
                ModelState.AddModelError($"images[{i}]", "Image URLs must be https links (at most 2000 characters) to the store's own image storage.");
            }
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var sellerId = await users.GetUserIdAsync(User, cancellationToken);
        var product = await seller.CreateProductAsync(sellerId, input, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, product);
    }

    [HttpGet("orders")]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> ListOrders(CancellationToken cancellationToken)
    {
        var sellerId = await users.GetUserIdAsync(User, cancellationToken);
        return Ok(await seller.ListOrdersAsync(sellerId, cancellationToken));
    }

    /// <summary>Parameters for a direct browser upload to Cloudinary. The API secret never leaves the server.</summary>
    [HttpPost("uploads/signature")]
    public ActionResult<UploadSignatureResponse> CreateUploadSignature()
    {
        if (!cloudinary.IsConfigured)
        {
            return Problem(title: "Image uploads aren't configured.", detail: "Set Cloudinary:CloudName, ApiKey and ApiSecret.", statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        var timestamp = clock.GetUtcNow().ToUnixTimeSeconds();
        var signature = CloudinarySigner.Sign(CloudinarySigner.UploadParameters(cloudinary.Folder, timestamp), cloudinary.ApiSecret!);
        return Ok(new UploadSignatureResponse(cloudinary.CloudName!, cloudinary.ApiKey!, timestamp, signature, cloudinary.Folder));
    }
}

/// <summary>The UploadSignature schema.</summary>
public record UploadSignatureResponse(string CloudName, string ApiKey, long Timestamp, string Signature, string Folder);
