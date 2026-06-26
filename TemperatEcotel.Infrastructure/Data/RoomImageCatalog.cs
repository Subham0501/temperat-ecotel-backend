using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TemperatEcotel.Domain.Entities;

namespace TemperatEcotel.Infrastructure.Data
{
    /// <summary>
    /// Static gallery paths from Frontend/public — each room gets a unique primary + extra photos.
    /// </summary>
    public static class RoomImageCatalog
    {
        public static readonly Dictionary<string, string[]> ByRoomNumber = new()
        {
            ["101"] = new[] { "/Room_With_plant.webp", "/Room.webp", "/Inside_room.jpg" },
            ["102"] = new[] { "/Inside_room.jpg", "/Inside_room_2.jpg", "/Room1.webp" },
            ["103"] = new[] { "/Next_Room.webp", "/Room_With_plant.webp", "/Room.webp" },
            ["201"] = new[] { "/Room.webp", "/Room_With_plant.webp", "/Inside_room_2.jpg" },
            ["202"] = new[] { "/Room1.webp", "/Room.webp", "/Inside_room.jpg" },
            ["203"] = new[] { "/Inside_room_2.jpg", "/Inside_room.jpg", "/Room1.webp" },
            ["301"] = new[] { "/Room_With_plant.webp", "/Next_Room.webp", "/Inside_room.jpg" },
            ["302"] = new[] { "/Inside_room.jpg", "/Room1.webp", "/Next_Room.webp" },
            ["303"] = new[] { "/Next_Room.webp", "/Room1.webp", "/Inside_room_2.jpg" },
            ["401"] = new[] { "/Room1.webp", "/Room_With_plant.webp", "/Room.webp" },
            ["402"] = new[] { "/Room.webp", "/Inside_room_2.jpg", "/Next_Room.webp" },
            ["403"] = new[] { "/Room_With_plant.webp", "/Next_Room.webp", "/Inside_room.jpg" }
        };

        public static Guid ImageId(string roomNumber, int index)
        {
            var room = int.Parse(roomNumber);
            return Guid.Parse($"55555555-5555-5555-5555-{room:D4}{index:D8}");
        }

        public static List<RoomImage> BuildSeedImages()
        {
            var list = new List<RoomImage>();
            foreach (var (roomNumber, urls) in ByRoomNumber)
            {
                var roomId = Guid.Parse($"11111111-1111-1111-1111-000000000{roomNumber}");
                for (var i = 0; i < urls.Length; i++)
                {
                    list.Add(new RoomImage
                    {
                        Id = ImageId(roomNumber, i),
                        RoomId = roomId,
                        ImageUrl = urls[i],
                        IsPrimary = i == 0,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
            return list;
        }

        public static async Task SyncRoomImagesAsync(ApplicationDbContext context)
        {
            foreach (var (roomNumber, urls) in ByRoomNumber)
            {
                var room = await context.Rooms
                    .Include(r => r.Images)
                    .FirstOrDefaultAsync(r => r.RoomNumber == roomNumber);

                if (room == null) continue;

                var expected = urls.ToList();
                var current = room.Images.OrderBy(i => i.IsPrimary ? 0 : 1).Select(i => i.ImageUrl).ToList();
                if (current.SequenceEqual(expected)) continue;

                context.RoomImages.RemoveRange(room.Images);
                for (var i = 0; i < urls.Length; i++)
                {
                    room.Images.Add(new RoomImage
                    {
                        Id = ImageId(roomNumber, i),
                        RoomId = room.Id,
                        ImageUrl = urls[i],
                        IsPrimary = i == 0
                    });
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
