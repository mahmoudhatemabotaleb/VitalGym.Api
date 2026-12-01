using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Plans;

public class PlanInputDto
{
    [Required(ErrorMessage = "اسم الباقة مطلوب")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(1, 36500, ErrorMessage = "المدة يجب أن تكون بين 1 و 36500 يوم")]
    public int DurationDays { get; set; }

    [Range(typeof(decimal), "0", "999999999", ErrorMessage = "السعر غير صحيح")]
    public decimal Price { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }
}
