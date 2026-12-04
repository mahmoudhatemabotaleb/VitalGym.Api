using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Domain.Entities;

// صف واحد بس (Id = 1) لإعدادات النادي كله
public class GymSettings
{
    public int Id { get; set; }
    public string GymName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string RenewalMessageTemplate { get; set; } = string.Empty;
}
