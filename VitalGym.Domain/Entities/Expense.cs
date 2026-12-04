using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using VitalGym.Domain.Enums;

namespace VitalGym.Domain.Entities;

public class Expense
{
    public Guid Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateOnly ExpenseDate { get; set; }   // تاريخ يوم بدون وقت
    public string? PaidTo { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    public string? ReferenceNo { get; set; }
}
