using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Dashboard;

public class ExpiringSubscriptionDto
{
    public Guid SubscriptionId { get; set; }
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MemberCode { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public DateOnly EndDate { get; set; }
    public int DaysLeft { get; set; }
}
