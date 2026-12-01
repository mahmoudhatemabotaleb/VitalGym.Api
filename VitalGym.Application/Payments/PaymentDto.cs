using VitalGym.Domain.Enums;

namespace VitalGym.Application.Payments;

public class PaymentDto
{
    public Guid Id { get; set; }
    public Guid MemberId { get; set; }
    public Guid? SubscriptionId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public PaymentMethod Method { get; set; }
    public string PaymentType { get; set; } = string.Empty;
    public string? ReferenceNo { get; set; }
    public string? Notes { get; set; }
}