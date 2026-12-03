using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using VitalGym.Domain.Enums;

namespace VitalGym.Domain.Entities;

public class ClassBooking
{
    public Guid Id { get; set; }

    public Guid ClassId { get; set; }
    public GymClass Class { get; set; } = null!;

    public Guid MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public DateTime BookedAt { get; set; }   // UTC
    public BookingStatus Status { get; set; } = BookingStatus.Booked;
}
