using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Dashboard;

public class DashboardDto
{
    public DateOnly Today { get; set; }

    public int TotalMembers { get; set; }
    public int ActiveSubscriptions { get; set; }
    public int TodayVisits { get; set; }

    // بترجع null لو المستخدم مالوش صلاحية يشوف الأرقام المالية
    public decimal? MonthIncome { get; set; }
    public decimal? MonthExpenses { get; set; }
    public decimal? MonthNet { get; set; }

    // العدد الكلي للاشتراكات اللي بتنتهي خلال 7 أيام (ممكن يزيد عن عدد القايمة)
    public int ExpiringSoonCount { get; set; }

    // أول 7 بس
    public List<ExpiringSubscriptionDto> ExpiringSoon { get; set; } = new();
}
