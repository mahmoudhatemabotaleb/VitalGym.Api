using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Reports;

public class DailyFinancialDto
{
    public DateOnly Date { get; set; }
    public decimal Income { get; set; }
    public decimal Expenses { get; set; }
    public decimal Net { get; set; }
    public int PaymentsCount { get; set; }
    public int ExpensesCount { get; set; }
}