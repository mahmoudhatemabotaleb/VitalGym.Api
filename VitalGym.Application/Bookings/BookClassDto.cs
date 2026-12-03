using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace VitalGym.Application.Bookings;

public class BookClassDto
{
    [Required]
    public Guid MemberId { get; set; }
}
