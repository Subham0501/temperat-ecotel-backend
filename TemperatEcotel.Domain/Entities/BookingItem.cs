using System;
using TemperatEcotel.Domain.Common;

namespace TemperatEcotel.Domain.Entities
{
    public class BookingItem : BaseEntity
    {
        public Guid BookingId { get; set; }
        public Guid RoomId { get; set; }
        public decimal PricePerNight { get; set; }

        public virtual Booking Booking { get; set; } = null!;
        public virtual Room Room { get; set; } = null!;
    }
}
