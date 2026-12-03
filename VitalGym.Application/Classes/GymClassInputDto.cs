using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace VitalGym.Application.Classes;

public class GymClassInputDto
{
    [Required(ErrorMessage = "اسم الحصة مطلوب")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public Guid? TrainerId { get; set; }

    // بتوقيت القاهرة، مثال: 2026-12-04T18:00:00
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }

    [Range(1, 10000, ErrorMessage = "السعة يجب أن تكون أكبر من صفر")]
    public int Capacity { get; set; }

    [StringLength(50)]
    public string? Room { get; set; }
}
