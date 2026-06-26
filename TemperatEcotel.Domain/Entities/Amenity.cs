using System.Collections.Generic;
using TemperatEcotel.Domain.Common;

namespace TemperatEcotel.Domain.Entities
{
    public class Amenity : BaseEntity
    {
        public string NameEn { get; set; } = string.Empty;
        public string NameNe { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;

        public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
