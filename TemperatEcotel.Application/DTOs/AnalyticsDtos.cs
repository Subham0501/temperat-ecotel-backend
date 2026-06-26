using System.Collections.Generic;

namespace TemperatEcotel.Application.DTOs
{
    public class DashboardAnalyticsDto
    {
        public decimal TotalRevenue { get; set; }
        public int TotalBookings { get; set; }
        public double OccupancyRate { get; set; }
        public int ActiveGuests { get; set; }
        
        public List<MonthlyRevenueDto> RevenueTrend { get; set; } = new List<MonthlyRevenueDto>();
        public List<RoomTypeOccupancyDto> RoomTypePerformance { get; set; } = new List<RoomTypeOccupancyDto>();
        public List<PaymentMethodShareDto> PaymentMethodShares { get; set; } = new List<PaymentMethodShareDto>();
    }

    public class MonthlyRevenueDto
    {
        public string Month { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
    }

    public class RoomTypeOccupancyDto
    {
        public string RoomType { get; set; } = string.Empty;
        public int BookingCount { get; set; }
        public decimal Revenue { get; set; }
    }

    public class PaymentMethodShareDto
    {
        public string PaymentMethod { get; set; } = string.Empty;
        public int TransactionCount { get; set; }
        public decimal Amount { get; set; }
    }
}
