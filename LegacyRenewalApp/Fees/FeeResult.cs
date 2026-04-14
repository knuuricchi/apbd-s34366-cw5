namespace LegacyRenewalApp.Fees;

public class FeeResult
{
    public decimal SupportFee { get; }
    public decimal PaymentFee { get; }
    public string Notes { get; }

    public FeeResult(decimal supportFee, decimal paymentFee, string notes)
    {
        SupportFee = supportFee;
        PaymentFee = paymentFee;
        Notes = notes;
    }
}