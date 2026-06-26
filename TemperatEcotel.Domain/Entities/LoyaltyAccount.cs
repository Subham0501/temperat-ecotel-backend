using System;
using TemperatEcotel.Domain.Common;

namespace TemperatEcotel.Domain.Entities
{
    public class LoyaltyAccount : BaseEntity
    {
        public Guid UserId { get; set; }
        public int PointsBalance { get; set; } = 0;
        public string Tier { get; set; } = "Bronze"; // Bronze, Silver, Gold, Platinum

        public virtual User User { get; set; } = null!;
    }
}
