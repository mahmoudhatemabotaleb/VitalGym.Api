using VitalGym.Application.Common;

namespace VitalGym.Application.Subscriptions;

public interface ISubscriptionService
{
    Task<PagedResult<SubscriptionDto>> GetListAsync(Guid? memberId, int page, int pageSize, CancellationToken ct);
    Task<SubscriptionDto> GetAsync(Guid id, CancellationToken ct);
    Task<SubscriptionDto> CreateAsync(CreateSubscriptionDto input, string? idempotencyKey, CancellationToken ct);
    Task<SubscriptionDto> CancelAsync(Guid id, CancellationToken ct);
    Task<ReceiptDto> GetReceiptAsync(Guid subscriptionId, CancellationToken ct);
}