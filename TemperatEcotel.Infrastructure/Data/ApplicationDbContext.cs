using Microsoft.EntityFrameworkCore;
using System;
using TemperatEcotel.Domain.Entities;
using TemperatEcotel.Domain.Enums;

namespace TemperatEcotel.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
        public DbSet<Room> Rooms { get; set; } = null!;
        public DbSet<RoomImage> RoomImages { get; set; } = null!;
        public DbSet<Amenity> Amenities { get; set; } = null!;
        public DbSet<Booking> Bookings { get; set; } = null!;
        public DbSet<BookingItem> BookingItems { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;
        public DbSet<Coupon> Coupons { get; set; } = null!;
        public DbSet<SeasonalPrice> SeasonalPrices { get; set; } = null!;
        public DbSet<Review> Reviews { get; set; } = null!;
        public DbSet<LoyaltyAccount> LoyaltyAccounts { get; set; } = null!;
        public DbSet<WhatsAppInquiry> WhatsAppInquiries { get; set; } = null!;
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Relationships
            modelBuilder.Entity<Room>()
                .HasMany(r => r.Amenities)
                .WithMany(a => a.Rooms)
                .UsingEntity<Dictionary<string, object>>(
                    "RoomAmenities",
                    j => j.HasOne<Amenity>().WithMany().HasForeignKey("AmenityId"),
                    j => j.HasOne<Room>().WithMany().HasForeignKey("RoomId")
                );

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<RefreshToken>()
                .HasIndex(rt => rt.Token)
                .IsUnique();

            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.BookingNumber)
                .IsUnique();

            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.TransactionId)
                .IsUnique();

            modelBuilder.Entity<Coupon>()
                .HasIndex(c => c.Code)
                .IsUnique();

            // Set Decimal Precision
            modelBuilder.Entity<Room>().Property(r => r.BasePricePerNight).HasPrecision(18, 2);
            modelBuilder.Entity<Room>().Property(r => r.DiscountPrice).HasPrecision(18, 2);
            modelBuilder.Entity<Booking>().Property(b => b.TotalAmount).HasPrecision(18, 2);
            modelBuilder.Entity<Booking>().Property(b => b.TaxAmount).HasPrecision(18, 2);
            modelBuilder.Entity<Booking>().Property(b => b.ServiceCharge).HasPrecision(18, 2);
            modelBuilder.Entity<Booking>().Property(b => b.DiscountAmount).HasPrecision(18, 2);
            modelBuilder.Entity<Booking>().Property(b => b.FinalAmount).HasPrecision(18, 2);
            modelBuilder.Entity<BookingItem>().Property(bi => bi.PricePerNight).HasPrecision(18, 2);
            modelBuilder.Entity<Payment>().Property(p => p.Amount).HasPrecision(18, 2);
            modelBuilder.Entity<SeasonalPrice>().Property(sp => sp.PriceMultiplier).HasPrecision(5, 2);
            modelBuilder.Entity<SeasonalPrice>().Property(sp => sp.FixedPrice).HasPrecision(18, 2);
            modelBuilder.Entity<Coupon>().Property(c => c.DiscountValue).HasPrecision(18, 2);
            modelBuilder.Entity<Coupon>().Property(c => c.MinBookingAmount).HasPrecision(18, 2);

            // Seed Data
            var adminId = Guid.NewGuid();
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = adminId,
                FullName = "Admin Ashish",
                Email = "admin@ecotel.com",
                PhoneNumber = "+9779800000000",
                PasswordHash = "AQAAAAIAAYagAAAAEGqPcrf3aR6p435S2F8FvH889Q4uI/Gk9Bv2G8nB==", // hash of "Admin@123"
                Role = UserRole.Admin,
                IsActive = true
            });

            var amenity1 = Guid.NewGuid();
            var amenity2 = Guid.NewGuid();
            modelBuilder.Entity<Amenity>().HasData(
                new Amenity { Id = amenity1, NameEn = "High-speed Wi-Fi", NameNe = "द्रुत वाइफाइ", Icon = "wifi" },
                new Amenity { Id = amenity2, NameEn = "Air Conditioning", NameNe = "वातानुकूलन", Icon = "ac_unit" }
            );

            var rooms = new List<Room>();
            var roomNumbers = new[] { "101", "102", "103", "201", "202", "203", "301", "302", "303", "401", "402", "403" };
            
            foreach (var num in roomNumbers)
            {
                string type = "Double Room";
                decimal price = 2500m;
                BedType bed = BedType.Double;
                string descEn = "Clean, green, simple, sustainable room with working space, ample natural light, and attached spacious bathroom.";
                string descNe = "सफा, हरियो, सरल, दिगो कोठा, काम गर्ने ठाउँ, पर्याप्त प्राकृतिक प्रकाश र फराकिलो बाथरूम सहित।";

                if (num == "102")
                {
                    type = "Deluxe Room Queen size bed";
                    bed = BedType.Queen;
                    price = 2800m;
                }
                else if (num == "203")
                {
                    type = "Deluxe Twin bed";
                    bed = BedType.Twin;
                    price = 2500m;
                }
                else if (num.EndsWith("3"))
                {
                    type = "Family Room";
                    bed = BedType.King;
                    price = 3000m;
                }
                else if (num.EndsWith("1"))
                {
                    type = "Studio Room";
                    bed = BedType.Queen;
                    price = 2900m;
                }

                rooms.Add(new Room
                {
                    Id = Guid.Parse($"11111111-1111-1111-1111-000000000{num}"),
                    RoomNumber = num,
                    RoomType = type,
                    BasePricePerNight = price,
                    MaxGuests = type == "Family Room" ? 4 : 2,
                    BedType = bed,
                    HasAc = true,
                    HasWifi = true,
                    HasBalcony = num.StartsWith("3") || num.StartsWith("4"),
                    BathroomDetails = "Attached spacious bathroom with hot water",
                    Status = RoomStatus.Active,
                    DescriptionEn = descEn,
                    DescriptionNe = descNe
                });
            }
            modelBuilder.Entity<Room>().HasData(rooms);

            modelBuilder.Entity<RoomImage>().HasData(RoomImageCatalog.BuildSeedImages());

            // Seed Nepali Users for Reviews
            var nepaliUserId1 = Guid.Parse("22222222-2222-2222-2222-000000000001");
            var nepaliUserId2 = Guid.Parse("22222222-2222-2222-2222-000000000002");
            
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = nepaliUserId1,
                    FullName = "राम श्रेष्ठ",
                    Email = "ram@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEGqPcrf3aR6p435S2F8FvH889Q4uI/Gk9Bv2G8nB==",
                    Role = UserRole.Guest,
                    IsActive = true
                },
                new User
                {
                    Id = nepaliUserId2,
                    FullName = "सीता गुरुङ",
                    Email = "sita@example.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEGqPcrf3aR6p435S2F8FvH889Q4uI/Gk9Bv2G8nB==",
                    Role = UserRole.Guest,
                    IsActive = true
                }
            );

            // Seed Nepali Reviews
            // For seeding reviews, we need a booking. We will create a dummy booking first.
            var dummyBookingId1 = Guid.Parse("33333333-3333-3333-3333-000000000001");
            var dummyBookingId2 = Guid.Parse("33333333-3333-3333-3333-000000000002");

            modelBuilder.Entity<Booking>().HasData(
                new Booking
                {
                    Id = dummyBookingId1,
                    UserId = nepaliUserId1,
                    BookingNumber = "BK-1001",
                    CheckInDate = DateTime.UtcNow.AddDays(-10),
                    CheckOutDate = DateTime.UtcNow.AddDays(-8),
                    TotalAmount = 5000m,
                    FinalAmount = 5000m,
                    Status = BookingStatus.CheckedOut
                },
                new Booking
                {
                    Id = dummyBookingId2,
                    UserId = nepaliUserId2,
                    BookingNumber = "BK-1002",
                    CheckInDate = DateTime.UtcNow.AddDays(-5),
                    CheckOutDate = DateTime.UtcNow.AddDays(-3),
                    TotalAmount = 6000m,
                    FinalAmount = 6000m,
                    Status = BookingStatus.CheckedOut
                }
            );

            modelBuilder.Entity<Review>().HasData(
                new Review
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-000000000001"),
                    BookingId = dummyBookingId1,
                    UserId = nepaliUserId1,
                    Rating = 5,
                    Comment = "धेरै राम्रो सेवा र सफा कोठाहरू।", // "Very good service and clean rooms."
                    IsApproved = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-7)
                },
                new Review
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-000000000002"),
                    BookingId = dummyBookingId2,
                    UserId = nepaliUserId2,
                    Rating = 4,
                    Comment = "बाथरुम सफा थियो तर तातो पानी आउन केही समय लाग्यो।", // "Bathroom was clean but hot water took some time."
                    IsApproved = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                }
            );

        }
    }
}
