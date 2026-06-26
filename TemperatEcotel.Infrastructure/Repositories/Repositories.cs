using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TemperatEcotel.Application.Interfaces.Persistence;
using TemperatEcotel.Domain.Entities;
using TemperatEcotel.Domain.Enums;
using TemperatEcotel.Infrastructure.Data;

namespace TemperatEcotel.Infrastructure.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context) { }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await Context.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<User?> GetByRefreshTokenAsync(string token)
        {
            return await Context.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.RefreshTokens.Any(rt => rt.Token == token));
        }
    }

    public class RoomRepository : GenericRepository<Room>, IRoomRepository
    {
        public RoomRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Room?> GetRoomWithImagesAndAmenitiesAsync(Guid id)
        {
            return await Context.Rooms
                .AsNoTracking()
                .Include(r => r.Images)
                .Include(r => r.Amenities)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Room>> GetAllRoomsWithDetailsAsync()
        {
            return await Context.Rooms
                .AsNoTracking()
                .Include(r => r.Images)
                .Include(r => r.Amenities)
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();
        }

        public async Task<IEnumerable<Room>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut, int guests)
        {
            var bookedRoomIds = await Context.Bookings
                .AsNoTracking()
                .Where(b => (b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.CheckedIn) &&
                            checkIn < b.CheckOutDate && checkOut > b.CheckInDate)
                .SelectMany(b => b.BookingItems.Select(bi => bi.RoomId))
                .Distinct()
                .ToListAsync();

            return await Context.Rooms
                .AsNoTracking()
                .Include(r => r.Images)
                .Include(r => r.Amenities)
                .Where(r => r.Status == RoomStatus.Active &&
                            r.MaxGuests >= guests &&
                            !bookedRoomIds.Contains(r.Id))
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();
        }

        public async Task<bool> IsRoomAvailableAsync(Guid roomId, DateTime checkIn, DateTime checkOut)
        {
            // A room is NOT vacant if there is an overlapping reservation that is Confirmed or CheckedIn
            var overlappingBookingExists = await Context.Bookings
                .AsNoTracking()
                .Where(b => (b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.CheckedIn) &&
                            b.BookingItems.Any(bi => bi.RoomId == roomId))
                .AnyAsync(b => checkIn < b.CheckOutDate && checkOut > b.CheckInDate);

            return !overlappingBookingExists;
        }
    }

    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        public BookingRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Booking?> GetBookingByNumberAsync(string bookingNumber)
        {
            return await Context.Bookings
                .Include(b => b.BookingItems)
                    .ThenInclude(bi => bi.Room)
                .Include(b => b.Payments)
                .FirstOrDefaultAsync(b => b.BookingNumber == bookingNumber);
        }

        public async Task<Booking?> GetBookingWithDetailsAsync(Guid id)
        {
            return await Context.Bookings
                .Include(b => b.BookingItems)
                    .ThenInclude(bi => bi.Room)
                .Include(b => b.Payments)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Booking>> GetBookingsByUserIdAsync(Guid userId)
        {
            return await Context.Bookings
                .Include(b => b.BookingItems)
                    .ThenInclude(bi => bi.Room)
                .Include(b => b.Payments)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetActiveBookingsInRangeAsync(DateTime start, DateTime end)
        {
            return await Context.Bookings
                .Include(b => b.BookingItems)
                .Where(b => (b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.CheckedIn) &&
                            b.CheckInDate < end && b.CheckOutDate > start)
                .ToListAsync();
        }
    }

    public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
    {
        public PaymentRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Payment?> GetByTransactionIdAsync(string transactionId)
        {
            return await Context.Payments
                .FirstOrDefaultAsync(p => p.TransactionId == transactionId);
        }
    }

    public class CouponRepository : GenericRepository<Coupon>, ICouponRepository
    {
        public CouponRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Coupon?> GetByCodeAsync(string code)
        {
            return await Context.Coupons
                .FirstOrDefaultAsync(c => c.Code.ToUpper() == code.ToUpper() && c.IsActive);
        }
    }

    public class SeasonalPriceRepository : GenericRepository<SeasonalPrice>, ISeasonalPriceRepository
    {
        public SeasonalPriceRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<SeasonalPrice>> GetActiveSeasonalPricesAsync(DateTime start, DateTime end)
        {
            return await Context.SeasonalPrices
                .Where(sp => sp.IsActive && sp.StartDate < end && sp.EndDate > start)
                .ToListAsync();
        }
    }

    public class ReviewRepository : GenericRepository<Review>, IReviewRepository
    {
        public ReviewRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Review>> GetApprovedReviewsAsync()
        {
            return await Context.Reviews
                .Include(r => r.User)
                .Where(r => r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
    }
}
