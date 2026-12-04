using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace VitalGym.Application.Reports;

public class FinancialReportDto
{
    public DateOnly From { get; set; }
    public DateOnly To { get; set; }

    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal Net { get; set; }

    public int PaymentsCount { get; set; }
    public int ExpensesCount { get; set; }

    // عدد الأيام اللي حصل فيها حركة فعلية
    public int ActiveDaysCount { get; set; }

    public List<DailyFinancialDto> Days { get; set; } = new();
}