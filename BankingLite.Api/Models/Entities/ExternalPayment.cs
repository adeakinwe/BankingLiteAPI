using System.ComponentModel.DataAnnotations;

namespace BankingLite.Api.Models.Entities
{
    public class ExternalPayment
    {
        public long PaymentId { get; set; }
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public required string IdempotencyKey { get; set; }
        [Required]
        public required string Reference { get; set; }
        public DateTime CreatedAt { get; set;}
        [Required]
        public string Payload { get; set; } = string.Empty;
        public required string Status { get; set; }
    }
}