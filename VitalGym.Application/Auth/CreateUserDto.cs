using System.ComponentModel.DataAnnotations;

namespace VitalGym.Application.Auth;

public class CreateUserDto
{
    [Required(ErrorMessage = "الاسم مطلوب")]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
    [EmailAddress(ErrorMessage = "صيغة البريد غير صحيحة")]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "كلمة المرور مطلوبة")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "الدور مطلوب")]
    public string Role { get; set; } = string.Empty;
}