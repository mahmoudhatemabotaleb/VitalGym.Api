using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Cards;

public class MemberCardDto
{
    public Guid MemberId { get; set; }
    public string MemberCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateOnly JoinDate { get; set; }
    public string? PlanName { get; set; }
    public DateOnly? SubscriptionStartDate { get; set; }
    public DateOnly? SubscriptionEndDate { get; set; }
    public CardValidity Validity { get; set; }
    public string QrPayload { get; set; } = string.Empty;
}