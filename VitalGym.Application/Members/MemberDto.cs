using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.DTOs
{
    public class MemberDto
    {
        public Guid Id { get; set; }
        public string MemberCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Gender { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public DateOnly JoinDate { get; set; }
        public string? EmergencyPhone { get; set; }
        public string? Notes { get; set; }
        public bool IsActive { get; set; }
        public bool PhoneDuplicateWarning { get; set; }
    }
}
