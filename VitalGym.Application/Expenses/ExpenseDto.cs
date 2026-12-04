using VitalGym.Domain.Enums;

namespace VitalGym.Application.Expenses;

public class ExpenseDto
{
    public Guid Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateOnly ExpenseDate { get; set; }
    public string? PaidTo { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    public string? ReferenceNo { get; set; }
}