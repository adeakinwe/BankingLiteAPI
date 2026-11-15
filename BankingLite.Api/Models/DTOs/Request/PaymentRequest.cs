    public class PaymentRequest
    {
        public decimal amount { get; set; }
        public string? email { get; set; }
        public string? idempotencyKey { get; set; }
    }