using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TemperatEcotel.Domain.Entities;

namespace TemperatEcotel.Application.Interfaces.Persistence
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByRefreshTokenAsync(string token);
    }

    public interface IRoomRepository : IGenericRepository<Room>
    {
        Task<Room?> GetRoomWithImagesAndAmenitiesAsync(Guid id);
        Task<IEnumerable<Room>> GetAllRoomsWithDetailsAsync();
        Task<IEnumerable<Room>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut, int guests);
        Task<bool> IsRoomAvailableAsync(Guid roomId, DateTime checkIn, DateTime checkOut);
    }

    public interface IBookingRepository : IGenericRepository<Booking>
    {
        Task<Booking?> GetBookingByNumberAsync(string bookingNumber);
        Task<Booking?> GetBookingWithDetailsAsync(Guid id);
        Task<IEnumerable<Booking>> GetBookingsByUserIdAsync(Guid userId);
        Task<IEnumerable<Booking>> GetActiveBookingsInRangeAsync(DateTime start, DateTime end);
    }

    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<Payment?> GetByTransactionIdAsync(string transactionId);
    }

    public interface ICouponRepository : IGenericRepository<Coupon>
    {
        Task<Coupon?> GetByCodeAsync(string code);
    }

    public interface ISeasonalPriceRepository : IGenericRepository<SeasonalPrice>
    {
        Task<IEnumerable<SeasonalPrice>> GetActiveSeasonalPricesAsync(DateTime start, DateTime end);
    }

    public interface IReviewRepository : IGenericRepository<Review>
    {
        Task<IEnumerable<Review>> GetApprovedReviewsAsync();
    }

    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IRoomRepository Rooms { get; }
        IBookingRepository Bookings { get; }
        IPaymentRepository Payments { get; }
        ICouponRepository Coupons { get; }
        ISeasonalPriceRepository SeasonalPrices { get; }
        IReviewRepository Reviews { get; }
        IGenericRepository<Amenity> Amenities { get; }
        IGenericRepository<WhatsAppInquiry> WhatsAppInquiries { get; }
        IGenericRepository<AuditLog> AuditLogs { get; }
        IGenericRepository<LoyaltyAccount> LoyaltyAccounts { get; }
        Task<int> CompleteAsync();
    }
}
