using System;
using TemperatEcotel.Domain.Common;

namespace TemperatEcotel.Domain.Entities
{
    public class RoomImage : BaseEntity
    {
        public Guid RoomId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsPrimary { get; set; } = false;

        public virtual Room Room { get; set; } = null!;
    }
}
