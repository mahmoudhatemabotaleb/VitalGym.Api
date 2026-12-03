using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Cards;

public interface IMemberCardService
{
    Task<MemberCardDto> GetCardAsync(Guid memberId, CancellationToken ct);
    Task<byte[]> GetQrPngAsync(Guid memberId, CancellationToken ct);
}
