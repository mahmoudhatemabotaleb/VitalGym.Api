using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Domain.Entities;

public class DailyCashClosing
{
    public Guid Id { get; set; }
    public DateOnly BusinessDate { get; set; }

    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal CashIncome { get; set; }
    public decimal CashExpenses { get; set; }
    public decimal ExpectedCash { get; set; }
    public decimal ActualCash { get; set; }
    public decimal Difference { get; set; }

    public int PaymentsCount { get; set; }
    public int ExpensesCount { get; set; }

    public string? Notes { get; set; }
    public string? ClosedBy { get; set; }
    public DateTime ClosedAtUtc { get; set; }
}
