using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Settings;

public class RenewalMessageDto
{
    public Guid SubscriptionId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    // رابط واتساب جاهز يفتحه الموظف بنفسه. النظام مبيبعتش حاجة
    public string WhatsAppUrl { get; set; } = string.Empty;
}
