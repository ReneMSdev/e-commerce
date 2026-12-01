namespace QuickCart.Api.Domain;

/// <summary>
/// The spec's totals rule (Order schema): tax is 2% of the subtotal rounded
/// down to a whole currency unit; shipping is free; amount = subtotal + tax.
/// The frontend's checkout display (frontend/lib/format.js) uses the same rule.
/// </summary>
public static class OrderTotals
{
    public const decimal TaxRate = 0.02m;

    public static (decimal Subtotal, decimal Tax, decimal Amount) Calculate(IEnumerable<(decimal UnitPrice, int Quantity)> lines)
    {
        var subtotal = lines.Sum(line => line.UnitPrice * line.Quantity);
        var tax = decimal.Floor(subtotal * TaxRate);
        return (subtotal, tax, subtotal + tax);
    }
}
