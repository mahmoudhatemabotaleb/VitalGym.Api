using VitalGym.Application.Common;
using VitalGym.Application.DTOs;

namespace VitalGym.Application.Members;

public interface IMemberService
{
    Task<PagedResult<MemberDto>> GetListAsync(string? search, int page, int pageSize, CancellationToken ct);
    Task<MemberDto> GetAsync(Guid id, CancellationToken ct);
    Task<MemberDto> CreateAsync(MemberInputDto input, CancellationToken ct);
    Task<MemberDto> UpdateAsync(Guid id, MemberInputDto input, CancellationToken ct);
    Task<MemberDto> SetActiveAsync(Guid id, bool isActive, CancellationToken ct);
    Task<MemberActivityDto> GetActivityAsync(Guid id, CancellationToken ct);
}