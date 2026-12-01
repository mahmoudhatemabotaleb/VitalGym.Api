using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VitalGym.Domain.Enums;

namespace VitalGym.Domain.Entities
{
    public class MemberSubscription
    {
        public Guid Id { get; set; }

        public Guid MemberId { get; set; }
        public Member Member { get; set; } = null!;

        public Guid PlanId { get; set; }
        public MembershipPlan Plan { get; set; } = null!;

        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public decimal PriceAtPurchase { get; set; }
        public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;
        public string? Notes { get; set; }
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
