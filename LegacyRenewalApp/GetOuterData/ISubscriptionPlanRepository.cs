namespace LegacyRenewalApp.GetOuterData;

public interface ISubscriptionPlanRepository
{
    SubscriptionPlan GetByCode(string code);
}