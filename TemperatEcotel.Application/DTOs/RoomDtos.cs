using System;
using System.Collections.Generic;
using TemperatEcotel.Domain.Enums;

namespace TemperatEcotel.Application.DTOs
{
    public class RoomDto
    {
        public Guid Id { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public decimal BasePricePerNight { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int MaxGuests { get; set; }
        public string BedType { get; set; } = string.Empty;
        public bool HasAc { get; set; }
        public bool HasWifi { get; set; }
        public bool HasBalcony { get; set; }
        public string? BathroomDetails { get; set; }
        public string Status { get; set; } = string.Empty;
        public string DescriptionEn { get; set; } = string.Empty;
        public string DescriptionNe { get; set; } = string.Empty;
        public List<string> ImageUrls { get; set; } = new List<string>();
        public List<RoomImageDto> Images { get; set; } = new List<RoomImageDto>();
        public List<string> Amenities { get; set; } = new List<string>();
    }

    public class RoomImageDto
    {
        public Guid Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
    }

    public class RoomStatusUpdateDto
    {
        public string Status { get; set; } = string.Empty;
    }

    public class CreateRoomDto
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
        public List<string> ImageUrls { get; set; } = new List<string>();
        public List<Guid> AmenityIds { get; set; } = new List<Guid>();
    }

    public class RoomSearchRequest
    {
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public int Guests { get; set; } = 1;
    }
}
