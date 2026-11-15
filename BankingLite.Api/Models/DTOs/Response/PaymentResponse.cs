namespace BankingLite.Api.Models.DTOs
{
     public class PaymentResponse
    {
        public bool Success { get; set; }
        public string? Reference { get; set; }
        public string? Message { get; set; }
    }   
}