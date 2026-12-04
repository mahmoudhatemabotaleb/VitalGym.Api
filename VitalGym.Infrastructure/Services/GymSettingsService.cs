using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using VitalGym.Application.Common;
using VitalGym.Application.Settings;
using VitalGym.Domain.Entities;
using VitalGym.Domain.Enums;
using VitalGym.Infrastructure.Configurations;
using VitalGym.Infrastructure.Data;

namespace VitalGym.Infrastructure.Services;

public class GymSettingsService : IGymSettingsService
{
    private static readonly HashSet<string> AllowedTokens =
        new(StringComparer.Ordinal) { "name", "gym", "plan", "date" };

    private static readonly Regex TokenRegex = new(@"\{(\w+)\}", RegexOptions.Compiled);

    private readonly AppDbContext _db;

    public GymSettingsService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<GymSettingsDto> GetAsync(CancellationToken ct)
    {
        var settings = await GetOrCreateAsync(false, ct);
        return ToDto(settings);
    }

    public async Task<GymSettingsDto> UpdateAsync(GymSettingsInputDto input, CancellationToken ct)
    {
        var template = input.RenewalMessageTemplate.Trim();

        if (string.IsNullOrWhiteSpace(template))
        {
            throw new BusinessRuleException("TEMPLATE_REQUIRED", "نص رسالة التجديد مطلوب");
        }

        var unknown = TokenRegex.Matches(template)
            .Select(m => m.Groups[1].Value)
            .Where(t => !AllowedTokens.Contains(t))
            .Distinct()
            .ToList();

        if (unknown.Count > 0)
        {
            throw new BusinessRuleException("INVALID_TEMPLATE_TOKEN",
                "رموز غير مسموحة: " + string.Join(", ", unknown.Select(t => "{" + t + "}"))
                + ". المسموح: {name} {gym} {plan} {date}");
        }

        var settings = await GetOrCreateAsync(true, ct);

        settings.GymName = input.GymName.Trim();
        settings.Phone = input.Phone.NullIfBlank();
        settings.Address = input.Address.NullIfBlank();
        settings.RenewalMessageTemplate = template;

        await _db.SaveChangesAsync(ct);

        return ToDto(settings);
    }

    public async Task<RenewalMessageDto> BuildRenewalMessageAsync(Guid subscriptionId, CancellationToken ct)
    {
        var subscription = await _db.Subscriptions
            .AsNoTracking()
            .Include(s => s.Member)
            .Include(s => s.Plan)
            .FirstOrDefaultAsync(s => s.Id == subscriptionId, ct)
            ?? throw new NotFoundException("الاشتراك غير موجود");

        if (subscription.Status == SubscriptionStatus.Cancelled)
        {
            throw new BusinessRuleException("SUBSCRIPTION_CANCELLED", "لا يمكن تجهيز رسالة تجديد لاشتراك ملغي");
        }

        var settings = await GetOrCreateAsync(false, ct);

        var values = new Dictionary<string, string>
        {
            ["name"] = subscription.Member.FullName,
            ["gym"] = settings.GymName,
            ["plan"] = subscription.Plan.Name,
            ["date"] = subscription.EndDate.ToString("yyyy-MM-dd")
        };

        // استبدال مرة واحدة بس: لو اسم العضو فيه {gym} مثلا مش هيتبدل تاني
        var message = TokenRegex.Replace(settings.RenewalMessageTemplate,
            m => values.TryGetValue(m.Groups[1].Value, out var value) ? value : m.Value);

        return new RenewalMessageDto
        {
            SubscriptionId = subscription.Id,
            MemberName = subscription.Member.FullName,
            Message = message,
            WhatsAppUrl = BuildWhatsAppUrl(subscription.Member.Phone, message)
        };
    }

    // السطر الوحيد في النظام اللي بيفترض إن الأرقام مصرية (0xxxxxxxxxx ← 20xxxxxxxxxx).
    // لو النادي هيتنقل لدولة تانية، ده يتغير مع قرار العملة والمنطقة
    private static string BuildWhatsAppUrl(string phone, string message)
    {
        var digits = new string(phone.Where(char.IsDigit).ToArray());

        if (digits.StartsWith("00"))
        {
            digits = digits.Substring(2);
        }
        else if (digits.StartsWith("0"))
        {
            digits = "20" + digits.Substring(1);
        }

        return $"https://wa.me/{digits}?text={Uri.EscapeDataString(message)}";
    }

    private async Task<GymSettings> GetOrCreateAsync(bool tracking, CancellationToken ct)
    {
        var query = tracking ? _db.Settings : _db.Settings.AsNoTracking();
        var settings = await query.FirstOrDefaultAsync(s => s.Id == 1, ct);

        if (settings != null)
        {
            return settings;
        }

        settings = new GymSettings
        {
            Id = 1,
            GymName = "Gym Vital",
            RenewalMessageTemplate = GymSettingsConfiguration.DefaultTemplate
        };

        _db.Settings.Add(settings);
        await _db.SaveChangesAsync(ct);

        return settings;
    }

    private static GymSettingsDto ToDto(GymSettings s) => new()
    {
        GymName = s.GymName,
        Phone = s.Phone,
        Address = s.Address,
        RenewalMessageTemplate = s.RenewalMessageTemplate
    };
}