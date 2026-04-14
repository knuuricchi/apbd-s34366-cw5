namespace LegacyRenewalApp;

public interface IInputDataValidator
{
    void Validate(int customerId, string planCode, int seatCount, string paymentMethod);
    
}