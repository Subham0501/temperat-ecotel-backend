using System;
using TemperatEcotel.Domain.Common;

namespace TemperatEcotel.Domain.Entities
{
    public class SeasonalPrice : BaseEntity
    {
        public Guid? RoomId { get; set; } // Null applies to all rooms of specific types or globally
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal PriceMultiplier { get; set; } = 1.0m;
        public decimal? FixedPrice { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual Room? Room { get; set; }
    }
}
