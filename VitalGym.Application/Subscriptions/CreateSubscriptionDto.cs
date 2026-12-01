using System.ComponentModel.DataAnnotations;
using VitalGym.Domain.Enums;

namespace VitalGym.Application.Subscriptions;

public class CreateSubscriptionDto
{
    public Guid MemberId { get; set; }
    public Guid PlanId { get; set; }

    [Range(typeof(decimal), "0", "999999999", ErrorMessage = "المبلغ غير صحيح")]
    public decimal Amount { get; set; }

    public PaymentMethod? Method { get; set; }

    [StringLength(80)]
    public string? ReferenceNo { get; set; }

    [StringLength(500)]
    public string? PaymentNotes { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }
}