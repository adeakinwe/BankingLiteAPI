using BankingLite.Api.Models.DTOs;

namespace BankingLite.Api.Interface
{
    public interface IExternalPaymentRepo
    {
        Task<PaymentResponse>ProcessPayment(PaymentRequest request);
        Task<PaymentStatus>PaymentTransactionStatus(string idempotencyKey);
    }
}