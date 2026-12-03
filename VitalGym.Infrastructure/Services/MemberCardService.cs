using Microsoft.EntityFrameworkCore;
using QRCoder;
using VitalGym.Application.Cards;
using VitalGym.Application.Common;
using VitalGym.Domain.Enums;
using VitalGym.Infrastructure.Data;

namespace VitalGym.Infrastructure.Services;

public class MemberCardService : IMemberCardService
{
    private readonly AppDbContext _db;
    private readonly IClock _clock;

    public MemberCardService(AppDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<MemberCardDto> GetCardAsync(Guid memberId, CancellationToken ct)
    {
        var member = await _db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Id == memberId, ct)
            ?? throw new NotFoundException("العضو غير موجود");

        var today = _clock.Today;

        var subscriptions = await _db.Subscriptions
            .AsNoTracking()
            .Include(s => s.Plan)
            .Where(s => s.MemberId == memberId && s.Status == SubscriptionStatus.Active)
            .OrderByDescending(s => s.EndDate)
            .ToListAsync(ct);

        // الاشتراك الساري الأول، ولو مفيش بنعرض آخر اشتراك
        var current = subscriptions.FirstOrDefault(s => s.StartDate <= today && s.EndDate >= today);
        var shown = current ?? subscriptions.FirstOrDefault();

        CardValidity validity;

        if (!member.IsActive)
        {
            validity = CardValidity.Inactive;
        }
        else if (shown == null)
        {
            validity = CardValidity.NoSubscription;
        }
        else if (current != null)
        {
            validity = CardValidity.Valid;
        }
        else if (shown.StartDate > today)
        {
            validity = CardValidity.Upcoming;
        }
        else
        {
            validity = CardValidity.Expired;
        }

        return new MemberCardDto
        {
            MemberId = member.Id,
            MemberCode = member.MemberCode,
            FullName = member.FullName,
            JoinDate = member.JoinDate,
            PlanName = shown?.Plan.Name,
            SubscriptionStartDate = shown?.StartDate,
            SubscriptionEndDate = shown?.EndDate,
            Validity = validity,
            QrPayload = QrPayload.Build(member.Id, member.MemberCode)
        };
    }

    public async Task<byte[]> GetQrPngAsync(Guid memberId, CancellationToken ct)
    {
        var member = await _db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Id == memberId, ct)
            ?? throw new NotFoundException("العضو غير موجود");

        var payload = QrPayload.Build(member.Id, member.MemberCode);

        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        var png = new PngByteQRCode(data);

        return png.GetGraphic(20);
    }
}