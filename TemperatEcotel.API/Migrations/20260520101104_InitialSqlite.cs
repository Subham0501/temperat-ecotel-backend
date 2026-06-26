using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TemperatEcotel.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialSqlite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Amenities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    NameEn = table.Column<string>(type: "TEXT", nullable: false),
                    NameNe = table.Column<string>(type: "TEXT", nullable: false),
                    Icon = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Amenities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Action = table.Column<string>(type: "TEXT", nullable: false),
                    TableName = table.Column<string>(type: "TEXT", nullable: false),
                    RecordId = table.Column<string>(type: "TEXT", nullable: false),
                    OldValues = table.Column<string>(type: "TEXT", nullable: true),
                    NewValues = table.Column<string>(type: "TEXT", nullable: true),
                    Timestamp = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Coupons",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    DiscountType = table.Column<string>(type: "TEXT", nullable: false),
                    DiscountValue = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    MinBookingAmount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    MaxUses = table.Column<int>(type: "INTEGER", nullable: false),
                    UsesCount = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Coupons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    RoomNumber = table.Column<string>(type: "TEXT", nullable: false),
                    RoomType = table.Column<string>(type: "TEXT", nullable: false),
                    BasePricePerNight = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    DiscountPrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: true),
                    MaxGuests = table.Column<int>(type: "INTEGER", nullable: false),
                    BedType = table.Column<int>(type: "INTEGER", nullable: false),
                    HasAc = table.Column<bool>(type: "INTEGER", nullable: false),
                    HasWifi = table.Column<bool>(type: "INTEGER", nullable: false),
                    HasBalcony = table.Column<bool>(type: "INTEGER", nullable: false),
                    BathroomDetails = table.Column<string>(type: "TEXT", nullable: true),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    DescriptionEn = table.Column<string>(type: "TEXT", nullable: false),
                    DescriptionNe = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    FullName = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoomAmenities",
                columns: table => new
                {
                    AmenityId = table.Column<Guid>(type: "TEXT", nullable: false),
                    RoomId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomAmenities", x => new { x.AmenityId, x.RoomId });
                    table.ForeignKey(
                        name: "FK_RoomAmenities_Amenities_AmenityId",
                        column: x => x.AmenityId,
                        principalTable: "Amenities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoomAmenities_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoomImages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    RoomId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: false),
                    IsPrimary = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoomImages_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SeasonalPrices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    RoomId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PriceMultiplier = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    FixedPrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeasonalPrices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeasonalPrices_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "WhatsAppInquiries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    GuestName = table.Column<string>(type: "TEXT", nullable: false),
                    GuestPhone = table.Column<string>(type: "TEXT", nullable: false),
                    RoomId = table.Column<Guid>(type: "TEXT", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CheckOutDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WhatsAppInquiries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WhatsAppInquiries_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    BookingNumber = table.Column<string>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CheckOutDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GuestName = table.Column<string>(type: "TEXT", nullable: false),
                    GuestEmail = table.Column<string>(type: "TEXT", nullable: false),
                    GuestPhone = table.Column<string>(type: "TEXT", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    TaxAmount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    ServiceCharge = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    FinalAmount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    CouponCode = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LoyaltyAccounts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PointsBalance = table.Column<int>(type: "INTEGER", nullable: false),
                    Tier = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoyaltyAccounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoyaltyAccounts_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Token = table.Column<string>(type: "TEXT", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedByIp = table.Column<string>(type: "TEXT", nullable: true),
                    RevokedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    RevokedByIp = table.Column<string>(type: "TEXT", nullable: true),
                    ReplacedByToken = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BookingItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    BookingId = table.Column<Guid>(type: "TEXT", nullable: false),
                    RoomId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PricePerNight = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookingItems_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookingItems_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    BookingId = table.Column<Guid>(type: "TEXT", nullable: false),
                    TransactionId = table.Column<string>(type: "TEXT", nullable: false),
                    PaymentMethod = table.Column<int>(type: "INTEGER", nullable: false),
                    Amount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    RawResponse = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    BookingId = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Rating = table.Column<int>(type: "INTEGER", nullable: false),
                    Comment = table.Column<string>(type: "TEXT", nullable: false),
                    IsApproved = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Amenities",
                columns: new[] { "Id", "CreatedAt", "Icon", "NameEn", "NameNe" },
                values: new object[,]
                {
                    { new Guid("88d32c01-1bc3-4c25-8081-be6d5f420a40"), new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(8914), "wifi", "High-speed Wi-Fi", "द्रुत वाइफाइ" },
                    { new Guid("ba135ada-7ac6-4023-b2bd-fc56915511b3"), new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(8936), "ac_unit", "Air Conditioning", "वातानुकूलन" }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "BasePricePerNight", "BathroomDetails", "BedType", "CreatedAt", "DescriptionEn", "DescriptionNe", "DiscountPrice", "HasAc", "HasBalcony", "HasWifi", "MaxGuests", "RoomNumber", "RoomType", "Status" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-000000000101"), 2900m, "Attached spacious bathroom with hot water", 1, new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9008), "Clean, green, simple, sustainable room with working space, ample natural light, and attached spacious bathroom.", "सफा, हरियो, सरल, दिगो कोठा, काम गर्ने ठाउँ, पर्याप्त प्राकृतिक प्रकाश र फराकिलो बाथरूम सहित।", null, true, false, true, 2, "101", "Studio Room", 0 },
                    { new Guid("11111111-1111-1111-1111-000000000102"), 2800m, "Attached spacious bathroom with hot water", 1, new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9058), "Clean, green, simple, sustainable room with working space, ample natural light, and attached spacious bathroom.", "सफा, हरियो, सरल, दिगो कोठा, काम गर्ने ठाउँ, पर्याप्त प्राकृतिक प्रकाश र फराकिलो बाथरूम सहित।", null, true, false, true, 2, "102", "Deluxe Room Queen size bed", 0 },
                    { new Guid("11111111-1111-1111-1111-000000000103"), 3000m, "Attached spacious bathroom with hot water", 0, new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9066), "Clean, green, simple, sustainable room with working space, ample natural light, and attached spacious bathroom.", "सफा, हरियो, सरल, दिगो कोठा, काम गर्ने ठाउँ, पर्याप्त प्राकृतिक प्रकाश र फराकिलो बाथरूम सहित।", null, true, false, true, 4, "103", "Family Room", 0 },
                    { new Guid("11111111-1111-1111-1111-000000000201"), 2900m, "Attached spacious bathroom with hot water", 1, new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9074), "Clean, green, simple, sustainable room with working space, ample natural light, and attached spacious bathroom.", "सफा, हरियो, सरल, दिगो कोठा, काम गर्ने ठाउँ, पर्याप्त प्राकृतिक प्रकाश र फराकिलो बाथरूम सहित।", null, true, false, true, 2, "201", "Studio Room", 0 },
                    { new Guid("11111111-1111-1111-1111-000000000202"), 2500m, "Attached spacious bathroom with hot water", 2, new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9081), "Clean, green, simple, sustainable room with working space, ample natural light, and attached spacious bathroom.", "सफा, हरियो, सरल, दिगो कोठा, काम गर्ने ठाउँ, पर्याप्त प्राकृतिक प्रकाश र फराकिलो बाथरूम सहित।", null, true, false, true, 2, "202", "Double Room", 0 },
                    { new Guid("11111111-1111-1111-1111-000000000203"), 2500m, "Attached spacious bathroom with hot water", 3, new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9091), "Clean, green, simple, sustainable room with working space, ample natural light, and attached spacious bathroom.", "सफा, हरियो, सरल, दिगो कोठा, काम गर्ने ठाउँ, पर्याप्त प्राकृतिक प्रकाश र फराकिलो बाथरूम सहित।", null, true, false, true, 2, "203", "Deluxe Twin bed", 0 },
                    { new Guid("11111111-1111-1111-1111-000000000301"), 2900m, "Attached spacious bathroom with hot water", 1, new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9158), "Clean, green, simple, sustainable room with working space, ample natural light, and attached spacious bathroom.", "सफा, हरियो, सरल, दिगो कोठा, काम गर्ने ठाउँ, पर्याप्त प्राकृतिक प्रकाश र फराकिलो बाथरूम सहित।", null, true, true, true, 2, "301", "Studio Room", 0 },
                    { new Guid("11111111-1111-1111-1111-000000000302"), 2500m, "Attached spacious bathroom with hot water", 2, new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9170), "Clean, green, simple, sustainable room with working space, ample natural light, and attached spacious bathroom.", "सफा, हरियो, सरल, दिगो कोठा, काम गर्ने ठाउँ, पर्याप्त प्राकृतिक प्रकाश र फराकिलो बाथरूम सहित।", null, true, true, true, 2, "302", "Double Room", 0 },
                    { new Guid("11111111-1111-1111-1111-000000000303"), 3000m, "Attached spacious bathroom with hot water", 0, new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9176), "Clean, green, simple, sustainable room with working space, ample natural light, and attached spacious bathroom.", "सफा, हरियो, सरल, दिगो कोठा, काम गर्ने ठाउँ, पर्याप्त प्राकृतिक प्रकाश र फराकिलो बाथरूम सहित।", null, true, true, true, 4, "303", "Family Room", 0 },
                    { new Guid("11111111-1111-1111-1111-000000000401"), 2900m, "Attached spacious bathroom with hot water", 1, new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9184), "Clean, green, simple, sustainable room with working space, ample natural light, and attached spacious bathroom.", "सफा, हरियो, सरल, दिगो कोठा, काम गर्ने ठाउँ, पर्याप्त प्राकृतिक प्रकाश र फराकिलो बाथरूम सहित।", null, true, true, true, 2, "401", "Studio Room", 0 },
                    { new Guid("11111111-1111-1111-1111-000000000402"), 2500m, "Attached spacious bathroom with hot water", 2, new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9191), "Clean, green, simple, sustainable room with working space, ample natural light, and attached spacious bathroom.", "सफा, हरियो, सरल, दिगो कोठा, काम गर्ने ठाउँ, पर्याप्त प्राकृतिक प्रकाश र फराकिलो बाथरूम सहित।", null, true, true, true, 2, "402", "Double Room", 0 },
                    { new Guid("11111111-1111-1111-1111-000000000403"), 3000m, "Attached spacious bathroom with hot water", 0, new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9198), "Clean, green, simple, sustainable room with working space, ample natural light, and attached spacious bathroom.", "सफा, हरियो, सरल, दिगो कोठा, काम गर्ने ठाउँ, पर्याप्त प्राकृतिक प्रकाश र फराकिलो बाथरूम सहित।", null, true, true, true, 4, "403", "Family Room", 0 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FullName", "IsActive", "PasswordHash", "PhoneNumber", "Role" },
                values: new object[,]
                {
                    { new Guid("0ff791af-0a10-4487-99a9-29b497c05c27"), new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(8826), "admin@ecotel.com", "Admin Ashish", true, "AQAAAAIAAYagAAAAEGqPcrf3aR6p435S2F8FvH889Q4uI/Gk9Bv2G8nB==", "+9779800000000", 0 },
                    { new Guid("22222222-2222-2222-2222-000000000001"), new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9292), "ram@example.com", "राम श्रेष्ठ", true, "AQAAAAIAAYagAAAAEGqPcrf3aR6p435S2F8FvH889Q4uI/Gk9Bv2G8nB==", null, 2 },
                    { new Guid("22222222-2222-2222-2222-000000000002"), new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9297), "sita@example.com", "सीता गुरुङ", true, "AQAAAAIAAYagAAAAEGqPcrf3aR6p435S2F8FvH889Q4uI/Gk9Bv2G8nB==", null, 2 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "BookingNumber", "CheckInDate", "CheckOutDate", "CouponCode", "CreatedAt", "DiscountAmount", "FinalAmount", "GuestEmail", "GuestName", "GuestPhone", "ServiceCharge", "Status", "TaxAmount", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-000000000001"), "BK-1001", new DateTime(2026, 5, 10, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9340), new DateTime(2026, 5, 12, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9354), null, new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9339), 0m, 5000m, "", "", "", 0m, 4, 0m, 5000m, new Guid("22222222-2222-2222-2222-000000000001") },
                    { new Guid("33333333-3333-3333-3333-000000000002"), "BK-1002", new DateTime(2026, 5, 15, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9365), new DateTime(2026, 5, 17, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9366), null, new DateTime(2026, 5, 20, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9364), 0m, 6000m, "", "", "", 0m, 4, 0m, 6000m, new Guid("22222222-2222-2222-2222-000000000002") }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "BookingId", "Comment", "CreatedAt", "IsApproved", "Rating", "UserId" },
                values: new object[,]
                {
                    { new Guid("44444444-4444-4444-4444-000000000001"), new Guid("33333333-3333-3333-3333-000000000001"), "धेरै राम्रो सेवा र सफा कोठाहरू।", new DateTime(2026, 5, 13, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9480), true, 5, new Guid("22222222-2222-2222-2222-000000000001") },
                    { new Guid("44444444-4444-4444-4444-000000000002"), new Guid("33333333-3333-3333-3333-000000000002"), "बाथरुम सफा थियो तर तातो पानी आउन केही समय लाग्यो।", new DateTime(2026, 5, 18, 10, 11, 2, 992, DateTimeKind.Utc).AddTicks(9486), true, 4, new Guid("22222222-2222-2222-2222-000000000002") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookingItems_BookingId",
                table: "BookingItems",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingItems_RoomId",
                table: "BookingItems",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_BookingNumber",
                table: "Bookings",
                column: "BookingNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_UserId",
                table: "Bookings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Coupons_Code",
                table: "Coupons",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoyaltyAccounts_UserId",
                table: "LoyaltyAccounts",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_BookingId",
                table: "Payments",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_TransactionId",
                table: "Payments",
                column: "TransactionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_Token",
                table: "RefreshTokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_BookingId",
                table: "Reviews",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId",
                table: "Reviews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomAmenities_RoomId",
                table: "RoomAmenities",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomImages_RoomId",
                table: "RoomImages",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_SeasonalPrices_RoomId",
                table: "SeasonalPrices",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppInquiries_RoomId",
                table: "WhatsAppInquiries",
                column: "RoomId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "BookingItems");

            migrationBuilder.DropTable(
                name: "Coupons");

            migrationBuilder.DropTable(
                name: "LoyaltyAccounts");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "RoomAmenities");

            migrationBuilder.DropTable(
                name: "RoomImages");

            migrationBuilder.DropTable(
                name: "SeasonalPrices");

            migrationBuilder.DropTable(
                name: "WhatsAppInquiries");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Amenities");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
