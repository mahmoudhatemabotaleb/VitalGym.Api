using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Domain.Entities;
public class AttendanceRecord
{
    public Guid Id { get; set; }

    public Guid MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public DateTime CheckInAt { get; set; }    // UTC
    public DateTime? CheckOutAt { get; set; }  // UTC، فاضي = الزيارة لسه مفتوحة

    public string? RecordedBy { get; set; }    // اسم الموظف اللي سجّل
    public string? Notes { get; set; }
}