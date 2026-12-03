using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Domain.Entities;

public class GymClass
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public Guid? TrainerId { get; set; }
    public Trainer? Trainer { get; set; }

    public DateTime StartsAt { get; set; }   // UTC
    public DateTime EndsAt { get; set; }     // UTC
    public int Capacity { get; set; }
    public string? Room { get; set; }
    public bool IsCancelled { get; set; }

    public ICollection<ClassBooking> Bookings { get; set; } = new List<ClassBooking>();
}
