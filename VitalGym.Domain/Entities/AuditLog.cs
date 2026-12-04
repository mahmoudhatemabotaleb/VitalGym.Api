using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Domain.Entities;

public class AuditLog
{
    public long Id { get; set; }
    public DateTime OccurredAtUtc { get; set; }

    public Guid? UserId { get; set; }
    public string? UserName { get; set; }

    public string Method { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string? QueryString { get; set; }

    public int StatusCode { get; set; }
    public long DurationMs { get; set; }
    public string? IpAddress { get; set; }
    public string? ErrorCode { get; set; }
}
