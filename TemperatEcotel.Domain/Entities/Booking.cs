using System;
using System.Collections.Generic;
using TemperatEcotel.Domain.Common;
using TemperatEcotel.Domain.Enums;

namespace TemperatEcotel.Domain.Entities
{
    public class Booking : BaseEntity
    {
        public string BookingNumber { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public string GuestEmail { get; set; } = string.Empty;
        public string GuestPhone { get; set; } = string.Empty;
        
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; } // VAT (13% in Nepal)
        public decimal ServiceCharge { get; set; } // Service Charge (10% in Nepal)
        public decimal DiscountAmount { get; set; } = 0;
        public decimal FinalAmount { get; set; }

        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public string? CouponCode { get; set; }

        public virtual User User { get; set; } = null!;
        public virtual ICollection<BookingItem> BookingItems { get; set; } = new List<BookingItem>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
