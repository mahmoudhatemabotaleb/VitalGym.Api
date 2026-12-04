using VitalGym.Application.Common;

namespace VitalGym.Application.Attendance;

public interface IAttendanceService
{
    Task<AttendanceDto> CheckInAsync(CheckInDto input, string? recordedBy, CancellationToken ct);
    Task<AttendanceDto> CheckOutAsync(CheckInDto input, CancellationToken ct);
    Task<PagedResult<AttendanceDto>> GetListAsync(
        DateOnly? from, DateOnly? to, Guid? memberId, bool openOnly, int page, int pageSize, CancellationToken ct);
    Task<(byte[] Content, string FileName)> ExportCsvAsync(
    DateOnly? from, DateOnly? to, Guid? memberId, bool openOnly, CancellationToken ct);
}