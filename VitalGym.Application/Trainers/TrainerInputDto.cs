using System.ComponentModel.DataAnnotations;

namespace VitalGym.Application.Trainers;

public class TrainerInputDto
{
    [Required(ErrorMessage = "الاسم مطلوب")]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم الهاتف مطلوب")]
    [StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "صيغة البريد غير صحيحة")]
    [StringLength(254)]
    public string? Email { get; set; }

    [StringLength(100)]
    public string? Specialty { get; set; }

    public DateOnly? HireDate { get; set; }
}