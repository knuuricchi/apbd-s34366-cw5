namespace LegacyRenewalApp.Taxes;

public class TaxCalc : ITaxCalc
{ 
    public TaxResult CalcTax(string country, decimal subtotal, decimal supportFee, decimal paymentFee) 
    {
        decimal taxRate = country switch
        {
            "Poland" => 0.23m,
            "Germany" => 0.19m,
            "Czech Republic" => 0.21m,
            "Norway" => 0.25m,
            _ => 0.20m
        };

        decimal taxBase = subtotal + supportFee + paymentFee;
        decimal taxAmount = taxBase * taxRate;
        decimal finalAmount = taxBase + taxAmount;
        string notes = string.Empty;

        if (finalAmount < 500m)
        {
            finalAmount = 500m;
            notes = "minimum invoice amount applied; ";
        }

        return new TaxResult(taxRate, taxAmount, finalAmount, notes);
    }
}