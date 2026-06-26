using System.Collections.Generic;
using TemperatEcotel.Domain.Common;
using TemperatEcotel.Domain.Enums;

namespace TemperatEcotel.Domain.Entities
{
    public class Room : BaseEntity
    {
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public decimal BasePricePerNight { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int MaxGuests { get; set; } = 2;
        public BedType BedType { get; set; } = BedType.Double;
        public bool HasAc { get; set; } = true;
        public bool HasWifi { get; set; } = true;
        public bool HasBalcony { get; set; } = false;
        public string? BathroomDetails { get; set; }
        public RoomStatus Status { get; set; } = RoomStatus.Active;
        
        public string DescriptionEn { get; set; } = string.Empty;
        public string DescriptionNe { get; set; } = string.Empty;

        public virtual ICollection<RoomImage> Images { get; set; } = new List<RoomImage>();
        public virtual ICollection<Amenity> Amenities { get; set; } = new List<Amenity>();
        public virtual ICollection<BookingItem> BookingItems { get; set; } = new List<BookingItem>();
        public virtual ICollection<SeasonalPrice> SeasonalPrices { get; set; } = new List<SeasonalPrice>();
    }
}
