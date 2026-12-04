using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.CashClosing;

public class CashClosingDto
{
    public Guid? Id { get; set; }
    public DateOnly BusinessDate { get; set; }

    // true = اليوم متقفل واللقطة محفوظة، false = ده ملخص مبدئي لسه متقفلش
    public bool IsClosed { get; set; }

    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetMovement { get; set; }
    public decimal CashIncome { get; set; }
    public decimal CashExpenses { get; set; }
    public decimal ExpectedCash { get; set; }

    public decimal? ActualCash { get; set; }
    public decimal? Difference { get; set; }

    public int PaymentsCount { get; set; }
    public int ExpensesCount { get; set; }

    public string? Notes { get; set; }
    public string? ClosedBy { get; set; }
    public DateTime? ClosedAtUtc { get; set; }
}
