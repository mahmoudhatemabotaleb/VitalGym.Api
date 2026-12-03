using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Bookings;

public interface IClassBookingService
{
    Task<List<BookingDto>> GetByClassAsync(Guid classId, bool includeCancelled, CancellationToken ct);
    Task<BookingDto> BookAsync(Guid classId, Guid memberId, CancellationToken ct);
    Task<BookingDto> CancelAsync(Guid bookingId, CancellationToken ct);
    Task<BookingDto> ConfirmAttendanceAsync(Guid bookingId, CancellationToken ct);
}
