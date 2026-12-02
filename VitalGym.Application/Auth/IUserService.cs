using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace VitalGym.Application.Auth;

public interface IUserService
{
    Task<List<UserDto>> GetListAsync(CancellationToken ct);
    Task<UserDto> CreateAsync(CreateUserDto input, CancellationToken ct);
    Task<UserDto> SetActiveAsync(Guid id, bool isActive, Guid currentUserId, CancellationToken ct);
}
