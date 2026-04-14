using System;
using System.Text;

namespace LegacyRenewalApp.Fees;

public class FeeCalc : IFeeCalc
{
    public FeeResult CalcFees(
        string planCode, 
        bool includePremiumSupport, 
        string paymentMethod, 
        decimal subtotalAfterDiscount)
    {
        decimal supportFee = 0m;
        var notesBuilder = new StringBuilder();

        if (includePremiumSupport)
        {
            supportFee = planCode switch
            {
                "START" => 250m,
                "PRO" => 400m,
                "ENTERPRISE" => 700m,
                _ => 0m
            };
            notesBuilder.Append("premium support included; ");
        }

        decimal baseForPaymentFee = subtotalAfterDiscount + supportFee;
        decimal paymentFee = paymentMethod switch
        {
            "CARD" => baseForPaymentFee * 0.02m,
            "BANK_TRANSFER" => baseForPaymentFee * 0.01m,
            "PAYPAL" => baseForPaymentFee * 0.035m,
            "INVOICE" => 0m,
            _ => throw new ArgumentException("Unsupported payment method")
        };

        if (paymentFee > 0 || paymentMethod == "INVOICE")
        {
            notesBuilder.Append($"{paymentMethod.ToLower().Replace("_", " ")} fee; ");
        }

        return new FeeResult(supportFee, paymentFee, notesBuilder.ToString().Trim());
    }
}