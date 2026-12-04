using System.ComponentModel.DataAnnotations;
using VitalGym.Domain.Enums;

namespace VitalGym.Application.Expenses;

public class ExpenseInputDto
{
    [Required(ErrorMessage = "التصنيف مطلوب")]
    [StringLength(80)]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "التفاصيل مطلوبة")]
    [StringLength(300)]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "المبلغ يجب أن يكون أكبر من صفر")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "تاريخ المصروف مطلوب")]
    public DateOnly? ExpenseDate { get; set; }

    [StringLength(150)]
    public string? PaidTo { get; set; }

    public PaymentMethod? PaymentMethod { get; set; }

    [StringLength(80)]
    public string? ReferenceNo { get; set; }
}