using System.ComponentModel.DataAnnotations;

namespace VitalGym.Application.CashClosing;

public class CloseCashDto
{
    [Required(ErrorMessage = "تاريخ اليوم مطلوب")]
    public DateOnly? Date { get; set; }

    [Range(typeof(decimal), "0", "999999999", ErrorMessage = "النقد الفعلي لا يمكن أن يكون سالبا")]
    public decimal ActualCash { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }
}