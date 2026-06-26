using System;
using TemperatEcotel.Domain.Common;

namespace TemperatEcotel.Domain.Entities
{
    public class WhatsAppInquiry : BaseEntity
    {
        public string GuestName { get; set; } = string.Empty;
        public string GuestPhone { get; set; } = string.Empty;
        public Guid RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Contacted, Completed

        public virtual Room Room { get; set; } = null!;
    }
}
