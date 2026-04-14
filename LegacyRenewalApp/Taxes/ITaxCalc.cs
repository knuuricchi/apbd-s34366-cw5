namespace LegacyRenewalApp.Taxes;

public interface ITaxCalc
{
    TaxResult CalcTax(string country, decimal subtotal, decimal supportFee, decimal paymentFee);
}