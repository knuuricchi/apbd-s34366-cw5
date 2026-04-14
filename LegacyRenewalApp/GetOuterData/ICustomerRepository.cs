namespace LegacyRenewalApp.GetOuterData;

public interface ICustomerRepository
{
    Customer GetById(int id);
}