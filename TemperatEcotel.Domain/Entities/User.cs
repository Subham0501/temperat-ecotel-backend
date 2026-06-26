using System.Collections.Generic;
using TemperatEcotel.Domain.Common;
using TemperatEcotel.Domain.Enums;

namespace TemperatEcotel.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Guest;
        public bool IsActive { get; set; } = true;

        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public virtual LoyaltyAccount? LoyaltyAccount { get; set; }
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
