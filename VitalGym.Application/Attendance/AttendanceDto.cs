using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace VitalGym.Application.Attendance;

public class AttendanceDto
{
    public Guid Id { get; set; }
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MemberCode { get; set; } = string.Empty;
    public DateTime CheckInAt { get; set; }
    public DateTime? CheckOutAt { get; set; }
    public string? RecordedBy { get; set; }

    // بتتملي وقت تسجيل الدخول بس (بيانات البطاقة اللي بتظهر للموظف)
    public string? PlanName { get; set; }
    public DateOnly? SubscriptionEndDate { get; set; }
}
