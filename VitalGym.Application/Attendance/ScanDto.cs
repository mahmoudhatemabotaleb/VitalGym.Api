using System.ComponentModel.DataAnnotations;

namespace VitalGym.Application.Attendance;

public class ScanDto
{
    [Required(ErrorMessage = "محتوى الـ QR مطلوب")]
    [StringLength(500)]
    public string Payload { get; set; } = string.Empty;
}