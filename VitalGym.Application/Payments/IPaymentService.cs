using VitalGym.Application.Common;

namespace VitalGym.Application.Payments;

public interface IPaymentService
{
    Task<PagedResult<PaymentDto>> GetListAsync(
        Guid? memberId, DateOnly? from, DateOnly? to, int page, int pageSize, CancellationToken ct);
}