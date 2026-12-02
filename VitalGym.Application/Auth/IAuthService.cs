using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Auth;

public interface IAuthService
{
    Task<LoginResultDto> LoginAsync(LoginDto input, CancellationToken ct);
}