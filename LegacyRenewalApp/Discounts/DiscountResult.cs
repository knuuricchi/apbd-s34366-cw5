namespace LegacyRenewalApp.Discounts;

public class DiscountResult
{
    public decimal Amount { get; }
    public string Notes { get; }

    public DiscountResult(decimal amount, string notes)
    {
        Amount = amount;
        Notes = notes;
    }
}