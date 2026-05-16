namespace QiSalfa.Services.Interfaces;

public interface IPaymentProcessingService
{
    Task ProcessDuePaymentsAsync();
}
