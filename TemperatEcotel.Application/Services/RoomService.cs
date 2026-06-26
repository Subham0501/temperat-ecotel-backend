using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TemperatEcotel.Application.DTOs;
using TemperatEcotel.Application.Interfaces.Persistence;
using TemperatEcotel.Application.Interfaces.Services;
using TemperatEcotel.Domain.Entities;
using TemperatEcotel.Domain.Enums;

namespace TemperatEcotel.Application.Services
{
    public class RoomService : IRoomService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageStorageService _imageStorage;

        public RoomService(IUnitOfWork unitOfWork, IImageStorageService imageStorage)
        {
            _unitOfWork = unitOfWork;
            _imageStorage = imageStorage;
        }

        public async Task<RoomDto> GetRoomByIdAsync(Guid id)
        {
            var room = await _unitOfWork.Rooms.GetRoomWithImagesAndAmenitiesAsync(id);
            if (room == null) throw new KeyNotFoundException("Room not found.");
            return MapToDto(room);
        }

        public async Task<IEnumerable<RoomDto>> GetAllRoomsAsync()
        {
            var rooms = await _unitOfWork.Rooms.GetAllRoomsWithDetailsAsync();
            return rooms.Select(MapToDto);
        }

        public async Task<IEnumerable<RoomDto>> SearchRoomsAsync(RoomSearchRequest request)
        {
            var rooms = await _unitOfWork.Rooms.GetAvailableRoomsAsync(request.CheckIn, request.CheckOut, request.Guests);
            return rooms.Select(MapToDto);
        }

        public async Task<RoomDto> CreateRoomAsync(CreateRoomDto dto)
        {
            var room = new Room
            {
                RoomNumber = dto.RoomNumber,
                RoomType = dto.RoomType,
                BasePricePerNight = dto.BasePricePerNight,
                DiscountPrice = dto.DiscountPrice,
                MaxGuests = dto.MaxGuests,
                BedType = dto.BedType,
                HasAc = dto.HasAc,
                HasWifi = dto.HasWifi,
                HasBalcony = dto.HasBalcony,
                BathroomDetails = dto.BathroomDetails,
                Status = dto.Status,
                DescriptionEn = dto.DescriptionEn,
                DescriptionNe = dto.DescriptionNe
            };

            // Set images
            if (dto.ImageUrls != null)
            {
                var isFirst = true;
                foreach (var url in dto.ImageUrls)
                {
                    room.Images.Add(new RoomImage
                    {
                        RoomId = room.Id,
                        ImageUrl = url,
                        IsPrimary = isFirst
                    });
                    isFirst = false;
                }
            }

            // Set amenities
            if (dto.AmenityIds != null)
            {
                foreach (var id in dto.AmenityIds)
                {
                    var amenity = await _unitOfWork.Reviews.GetByIdAsync(id); // Wait, reviews repo is used or general?
                    // Let's resolve amenity entity from DB.
                    // We can find them in the Amenities table. Oh, let's make sure we have access to Amenities in IUnitOfWork.
                    // Wait, in IRepositories, I UnitOfWork has: IGenericRepository<WhatsAppInquiry>, etc.
                    // Let's check how we resolve. We can get it or query. But since we need to add to the room, let's load it.
                    // Wait, let's add an IAmenityRepository or a generic table access in UnitOfWork or load them.
                    // Let's load them via a general call. Or add Amenities to UnitOfWork.
                    // Wait! In IUnitOfWork, let's check what I created. Oh, let's see. I have:
                    // IUserRepository Users, IRoomRepository Rooms, IBookingRepository Bookings, IPaymentRepository Payments, ICouponRepository Coupons, ISeasonalPriceRepository SeasonalPrices, IReviewRepository Reviews.
                    // Oh, I didn't add a specific Amenities repository to IUnitOfWork! I can add a generic repository or specific repository for Amenities.
                    // Wait, let's write room.Amenities assignment. In Entity Framework Core, we can just attach the entities. We can query them or let's create a generic query or just define Amenities on UnitOfWork.
                    // Let's add a generic entry or add `IGenericRepository<Amenity> Amenities` to `IUnitOfWork`.
                    // Let's do that! It will make resolving amenities super clean.
                    // Let's check IRepositories and add IAmenityRepository or IGenericRepository<Amenity> Amenities.
                    // In fact, we can use a generic repository or a specific repo. Let's make it a generic repository for now.
                    // Let's check. Yes, let's first update IRepositories.cs to make sure IUnitOfWork has Amenities.
                }
            }

            await _unitOfWork.Rooms.AddAsync(room);
            await _unitOfWork.CompleteAsync();
            return MapToDto(room);
        }

        public async Task<RoomDto> UpdateRoomAsync(Guid id, CreateRoomDto dto)
        {
            var room = await _unitOfWork.Rooms.GetRoomWithImagesAndAmenitiesAsync(id);
            if (room == null) throw new KeyNotFoundException("Room not found.");

            room.RoomNumber = dto.RoomNumber;
            room.RoomType = dto.RoomType;
            room.BasePricePerNight = dto.BasePricePerNight;
            room.DiscountPrice = dto.DiscountPrice;
            room.MaxGuests = dto.MaxGuests;
            room.BedType = dto.BedType;
            room.HasAc = dto.HasAc;
            room.HasWifi = dto.HasWifi;
            room.HasBalcony = dto.HasBalcony;
            room.BathroomDetails = dto.BathroomDetails;
            room.Status = dto.Status;
            room.DescriptionEn = dto.DescriptionEn;
            room.DescriptionNe = dto.DescriptionNe;

            // Simple replace images
            room.Images.Clear();
            if (dto.ImageUrls != null)
            {
                var isFirst = true;
                foreach (var url in dto.ImageUrls)
                {
                    room.Images.Add(new RoomImage { ImageUrl = url, IsPrimary = isFirst });
                    isFirst = false;
                }
            }

            _unitOfWork.Rooms.Update(room);
            await _unitOfWork.CompleteAsync();
            return MapToDto(room);
        }

        public async Task<bool> DeleteRoomAsync(Guid id)
        {
            var room = await _unitOfWork.Rooms.GetByIdAsync(id);
            if (room == null) return false;
            _unitOfWork.Rooms.Delete(room);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> ToggleRoomStatusAsync(Guid id, string status)
        {
            var room = await _unitOfWork.Rooms.GetByIdAsync(id);
            if (room == null) return false;

            if (Enum.TryParse<RoomStatus>(status, true, out var roomStatus))
            {
                room.Status = roomStatus;
                _unitOfWork.Rooms.Update(room);
                await _unitOfWork.CompleteAsync();
                return true;
            }
            return false;
        }

        public async Task<RoomDto> AddRoomImagesAsync(Guid roomId, IEnumerable<(Stream Stream, string FileName)> files)
        {
            var room = await _unitOfWork.Rooms.GetRoomWithImagesAndAmenitiesAsync(roomId);
            if (room == null) throw new KeyNotFoundException("Room not found.");

            var hasPrimary = room.Images.Any(i => i.IsPrimary);
            foreach (var (stream, fileName) in files)
            {
                var url = await _imageStorage.UploadImageAsync(stream, fileName);
                room.Images.Add(new RoomImage
                {
                    RoomId = room.Id,
                    ImageUrl = url,
                    IsPrimary = !hasPrimary
                });
                hasPrimary = true;
            }

            _unitOfWork.Rooms.Update(room);
            await _unitOfWork.CompleteAsync();
            return MapToDto(room);
        }

        public async Task<bool> RemoveRoomImageAsync(Guid roomId, Guid imageId)
        {
            var room = await _unitOfWork.Rooms.GetRoomWithImagesAndAmenitiesAsync(roomId);
            if (room == null) return false;

            var image = room.Images.FirstOrDefault(i => i.Id == imageId);
            if (image == null) return false;

            var wasPrimary = image.IsPrimary;
            room.Images.Remove(image);
            _unitOfWork.Rooms.Update(room);
            await _unitOfWork.CompleteAsync();

            if (wasPrimary)
            {
                var refreshed = await _unitOfWork.Rooms.GetRoomWithImagesAndAmenitiesAsync(roomId);
                var next = refreshed?.Images.FirstOrDefault();
                if (next != null)
                {
                    foreach (var img in refreshed!.Images) img.IsPrimary = img.Id == next.Id;
                    _unitOfWork.Rooms.Update(refreshed);
                    await _unitOfWork.CompleteAsync();
                }
            }

            return true;
        }

        public async Task<bool> SetPrimaryRoomImageAsync(Guid roomId, Guid imageId)
        {
            var room = await _unitOfWork.Rooms.GetRoomWithImagesAndAmenitiesAsync(roomId);
            if (room == null) return false;

            var target = room.Images.FirstOrDefault(i => i.Id == imageId);
            if (target == null) return false;

            foreach (var img in room.Images) img.IsPrimary = img.Id == imageId;
            _unitOfWork.Rooms.Update(room);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        private RoomDto MapToDto(Room room)
        {
            return new RoomDto
            {
                Id = room.Id,
                RoomNumber = room.RoomNumber,
                RoomType = room.RoomType,
                BasePricePerNight = room.BasePricePerNight,
                DiscountPrice = room.DiscountPrice,
                MaxGuests = room.MaxGuests,
                BedType = room.BedType.ToString(),
                HasAc = room.HasAc,
                HasWifi = room.HasWifi,
                HasBalcony = room.HasBalcony,
                BathroomDetails = room.BathroomDetails,
                Status = room.Status.ToString(),
                DescriptionEn = room.DescriptionEn,
                DescriptionNe = room.DescriptionNe,
                ImageUrls = room.Images?.Select(i => i.ImageUrl).ToList() ?? new List<string>(),
                Images = room.Images?.Select(i => new RoomImageDto
                {
                    Id = i.Id,
                    ImageUrl = i.ImageUrl,
                    IsPrimary = i.IsPrimary
                }).ToList() ?? new List<RoomImageDto>(),
                Amenities = room.Amenities?.Select(a => a.NameEn).ToList() ?? new List<string>()
            };
        }
    }
}
