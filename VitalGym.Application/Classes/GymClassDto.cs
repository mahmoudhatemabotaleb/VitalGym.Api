using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Classes;

public class GymClassDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? TrainerId { get; set; }
    public string TrainerName { get; set; } = string.Empty;
    public DateTime StartsAt { get; set; }   // بتوقيت القاهرة
    public DateTime EndsAt { get; set; }     // بتوقيت القاهرة
    public int Capacity { get; set; }
    public int BookedCount { get; set; }
    public int AvailableSeats { get; set; }
    public string? Room { get; set; }
    public bool IsCancelled { get; set; }
}   }
}
