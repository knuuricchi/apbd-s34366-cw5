namespace LegacyRenewalApp.Fees;

public interface IFeeCalc
{
    FeeResult CalcFees(
        string planCode, 
        bool includePremiumSupport, 
        string paymentMethod, 
        decimal subtotalAfterDiscount);
}