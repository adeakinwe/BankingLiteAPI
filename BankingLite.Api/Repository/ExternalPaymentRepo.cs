using System.Text.Json;
using BankingLite.Api.Data;
using BankingLite.Api.Interface;
using BankingLite.Api.Models.DTOs;
using BankingLite.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankingLite.Api.Repository
{
    public class ExternalPaymentRepo : IExternalPaymentRepo
    {
        private readonly BankingLiteDbContext _context;

        public ExternalPaymentRepo(BankingLiteDbContext context)
        {
            _context = context;
        }

        public async Task<PaymentStatus> PaymentTransactionStatus(string idempotencyKey)
        {
            string key = idempotencyKey.Trim();

           var result = await _context.ExternalPayment.Where(p => p.IdempotencyKey == key)
           .Select(p => new PaymentStatus
           {
               Message = $"Transaction successful on {p.CreatedAt}",
               Reference = p.Reference,
               Status = p.Status
           }).FirstOrDefaultAsync();

           if (result != null) return result;
           else
            {
                return new PaymentStatus
                {
                    Message = "Transaction not found",
                    Reference = "",
                    Status = "Not Found"
                };
            }
        }

        public async Task<PaymentResponse> ProcessPayment(PaymentRequest request)
        {
            if (request.amount <= 0)
                throw new ArgumentException("Transfer amount must be positive.", nameof(request));

            if (string.IsNullOrEmpty(request.email))
                throw new InvalidOperationException("email is missing.");

            if (string.IsNullOrEmpty(request.idempotencyKey))
                throw new InvalidOperationException("idempotency key is missing.");

            var existingPayment = await _context.ExternalPayment.Where(u => u.IdempotencyKey == request.idempotencyKey)
                                .FirstOrDefaultAsync();
            if (existingPayment != null)
            {
                return new PaymentResponse
                {
                    Message = $"Transaction successful on {existingPayment.CreatedAt}",
                    Reference = existingPayment.Reference,
                    Success = true,
                    Status = existingPayment.Status
                };
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var payment = new ExternalPayment
                {
                    Email = request.email,
                    Amount = request.amount,
                    IdempotencyKey = request.idempotencyKey,
                    Reference = Guid.NewGuid().ToString(),
                    CreatedAt = DateTime.UtcNow,
                    Payload = JsonSerializer.Serialize(request),
                    Status = request.amount >= 50 ? "Successful" : "Failed"
                };

                _context.ExternalPayment.Add(payment);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                var paymentResponse = new PaymentResponse
                {
                    Success = true,
                    Message = "Payment processed succesfully",
                    Reference = payment.Reference,
                    Status = payment.Status
                };
                
                await Task.Delay(15000); //testing timeout for 15 secs
                return paymentResponse;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}