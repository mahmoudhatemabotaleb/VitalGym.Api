using System.ComponentModel.DataAnnotations;

namespace VitalGym.Application.Settings;

public class GymSettingsInputDto
{
    [Required(ErrorMessage = "اسم النادي مطلوب")]
    [StringLength(100)]
    public string GymName { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Phone { get; set; }

    [StringLength(300)]
    public string? Address { get; set; }

    [Required(ErrorMessage = "نص رسالة التجديد مطلوب")]
    [StringLength(1000)]
    public string RenewalMessageTemplate { get; set; } = string.Empty;
}