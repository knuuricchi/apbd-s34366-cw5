namespace LegacyRenewalApp.Taxes;

public class TaxResult
{
    public decimal TaxRate { get; }
    public decimal TaxAmount { get; }
    public decimal FinalAmount { get; }
    public string Notes { get; }

    public TaxResult(decimal taxRate, decimal taxAmount, decimal finalAmount, string notes)
    {
        TaxRate = taxRate;
        TaxAmount = taxAmount;
        FinalAmount = finalAmount;
        Notes = notes;
    }
}