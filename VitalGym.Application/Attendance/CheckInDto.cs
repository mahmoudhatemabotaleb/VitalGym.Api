using System.ComponentModel.DataAnnotations;

namespace VitalGym.Application.Attendance;

public class CheckInDto
{
    [Required]
    public Guid MemberId { get; set; }

    // اختياري: لو جاي من QR بنطابقه مع كود العضو المحفوظ
    [StringLength(20)]
    public string? MemberCode { get; set; }
}