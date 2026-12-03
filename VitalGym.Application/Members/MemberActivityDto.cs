using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Members;

public class MemberActivityDto
{
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MemberCode { get; set; } = string.Empty;
    public int VisitCount { get; set; }
    public decimal TotalPaid { get; set; }
    public int ActiveSubscriptions { get; set; }
    public List<ActivityEventDto> Timeline { get; set; } = new();
}