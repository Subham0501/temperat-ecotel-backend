using System;

namespace TemperatEcotel.Application.DTOs
{
    public class PaymentDto
    {
        public Guid Id { get; set; }
        public Guid BookingId { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; }
    }

    public class ProcessPaymentRequest
    {
        public Guid BookingId { get; set; }
        public string PaymentMethod { get; set; } = string.Empty; // Stripe, Khalti, Esewa
        public string GatewayToken { get; set; } = string.Empty;  // Stripe Token / Khalti Token / eSewa signature
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD"; // USD or NPR
    }

    public class PaymentVerificationRequest
    {
        public Guid BookingId { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string TransactionId { get; set; } = string.Empty;
        public string? ExtraData { get; set; } // Khalti token, or eSewa oid/amt/refid
    }
}
