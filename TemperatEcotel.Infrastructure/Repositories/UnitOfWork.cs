using System;
using System.Threading.Tasks;
using TemperatEcotel.Application.Interfaces.Persistence;
using TemperatEcotel.Domain.Entities;
using TemperatEcotel.Infrastructure.Data;

namespace TemperatEcotel.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Users = new UserRepository(_context);
            Rooms = new RoomRepository(_context);
            Bookings = new BookingRepository(_context);
            Payments = new PaymentRepository(_context);
            Coupons = new CouponRepository(_context);
            SeasonalPrices = new SeasonalPriceRepository(_context);
            Reviews = new ReviewRepository(_context);
            Amenities = new GenericRepository<Amenity>(_context);
            WhatsAppInquiries = new GenericRepository<WhatsAppInquiry>(_context);
            AuditLogs = new GenericRepository<AuditLog>(_context);
            LoyaltyAccounts = new GenericRepository<LoyaltyAccount>(_context);
        }

        public IUserRepository Users { get; }
        public IRoomRepository Rooms { get; }
        public IBookingRepository Bookings { get; }
        public IPaymentRepository Payments { get; }
        public ICouponRepository Coupons { get; }
        public ISeasonalPriceRepository SeasonalPrices { get; }
        public IReviewRepository Reviews { get; }
        public IGenericRepository<Amenity> Amenities { get; }
        public IGenericRepository<WhatsAppInquiry> WhatsAppInquiries { get; }
        public IGenericRepository<AuditLog> AuditLogs { get; }
        public IGenericRepository<LoyaltyAccount> LoyaltyAccounts { get; }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
