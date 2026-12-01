using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VitalGym.Domain.Enums;

namespace VitalGym.Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; set; }

        public Guid MemberId { get; set; }
        public Member Member { get; set; } = null!;

        public Guid? SubscriptionId { get; set; }
        public MemberSubscription? Subscription { get; set; }

        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentMethod Method { get; set; }
        public string PaymentType { get; set; } = "Membership";
        public string? ReferenceNo { get; set; }
        public string? Notes { get; set; }
        public string? IdempotencyKey { get; set; }
    }
}
