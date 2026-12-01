using System.ComponentModel.DataAnnotations;
using QuickCart.Api.Domain;

namespace QuickCart.Api.Contracts;

/// <summary>
/// The ProductInput schema. Rules that need configuration (allowed image
/// hosts) are checked in the controller; everything else here.
/// </summary>
public class ProductInput : IValidatableObject
{
    [Required, StringLength(ProductLimits.Name), NoControlCharacters]
    public string? Name { get; init; }

    [Required, StringLength(ProductLimits.Description), NoControlCharacters(AllowLineBreaks = true)]
    public string? Description { get; init; }

    /// <summary>A string so only exact category names are accepted (enum parsing would ignore case).</summary>
    [Required]
    public string? Category { get; init; }

    [Required]
    public decimal? Price { get; init; }

    [Required]
    public decimal? OfferPrice { get; init; }

    [Required]
    public List<string>? Images { get; init; }

    /// <summary>The category as an enum. A method, not a property, so validation (which reads properties) never calls it on bad input.</summary>
    public Category GetCategory() => Enum.Parse<Category>(Category!);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Category is not null
            && (!Enum.TryParse<Category>(Category, ignoreCase: false, out var parsed)
                || !Enum.IsDefined(parsed)
                || parsed.ToString() != Category))
        {
            yield return new ValidationResult($"'{Category}' is not a valid category.", [nameof(Category)]);
        }

        foreach (var (field, value) in new[] { (nameof(Price), Price), (nameof(OfferPrice), OfferPrice) })
        {
            if (value is null) continue;
            if (value < 0 || value > ProductLimits.MaxPrice)
            {
                yield return new ValidationResult($"Must be between 0 and {ProductLimits.MaxPrice}.", [field]);
            }
            else if (decimal.Round(value.Value, 2) != value.Value)
            {
                yield return new ValidationResult("At most two decimal places.", [field]);
            }
        }

        if (Price is not null && OfferPrice is not null && OfferPrice > Price)
        {
            yield return new ValidationResult("Offer price can't be higher than the price.", [nameof(OfferPrice)]);
        }

        if (Images is not null && (Images.Count < ProductLimits.MinImages || Images.Count > ProductLimits.MaxImages))
        {
            yield return new ValidationResult($"Give {ProductLimits.MinImages} to {ProductLimits.MaxImages} images.", [nameof(Images)]);
        }
    }
}
