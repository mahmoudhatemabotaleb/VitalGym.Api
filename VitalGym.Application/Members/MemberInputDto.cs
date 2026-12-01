using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.DTOs
{
    public class MemberInputDto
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

        [RegularExpression("^(Male|Female|Other)$", ErrorMessage = "النوع يجب أن يكون Male أو Female أو Other")]
        public string? Gender { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        [StringLength(30)]
        public string? EmergencyPhone { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }
    }
}
