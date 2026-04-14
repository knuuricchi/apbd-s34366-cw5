namespace LegacyRenewalApp.Discounts;

public interface IDiscountCalc
{
    DiscountResult CalculateTotalDiscount(
        Customer customer, 
        SubscriptionPlan plan, 
        decimal baseAmount, 
        int seatCount, 
        bool useLoyaltyPoints);
}