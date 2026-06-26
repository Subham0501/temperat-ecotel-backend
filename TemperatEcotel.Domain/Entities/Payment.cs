using System;
using TemperatEcotel.Domain.Common;
using TemperatEcotel.Domain.Enums;

namespace TemperatEcotel.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public Guid BookingId { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public PaymentMethod PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD"; // USD or NPR
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public string? RawResponse { get; set; }

        public virtual Booking Booking { get; set; } = null!;
    }
}
