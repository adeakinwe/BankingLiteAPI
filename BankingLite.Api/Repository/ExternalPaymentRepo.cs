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
               Status = "Successful"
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

            if (await _context.ExternalPayment.AnyAsync(u => u.IdempotencyKey == request.idempotencyKey))
                throw new InvalidOperationException("idempotency key exist.");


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
                    Status = "Successful"
                };

                _context.ExternalPayment.Add(payment);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                var paymentResponse = new PaymentResponse
                {
                    Success = true,
                    Message = "Payment processed succesfully",
                    Reference = payment.Reference,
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