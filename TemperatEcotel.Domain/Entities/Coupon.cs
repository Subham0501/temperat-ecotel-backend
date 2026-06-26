using System;
using TemperatEcotel.Domain.Common;

namespace TemperatEcotel.Domain.Entities
{
    public class Coupon : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string DiscountType { get; set; } = "Percentage"; // Percentage, FixedAmount
        public decimal DiscountValue { get; set; }
        public decimal MinBookingAmount { get; set; } = 0;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MaxUses { get; set; } = 100;
        public int UsesCount { get; set; } = 0;
        public bool IsActive { get; set; } = true;

        public bool IsValid(decimal orderAmount)
        {
            return IsActive && 
                   DateTime.UtcNow >= StartDate && 
                   DateTime.UtcNow <= EndDate && 
                   UsesCount < MaxUses && 
                   orderAmount >= MinBookingAmount;
        }
    }
}
