using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VitalGym.Application.Auth;
using VitalGym.Application.Common;
using VitalGym.Infrastructure.Identity;

namespace VitalGym.Infrastructure.Services;

public class UserService : IUserService
{
    private static readonly string[] AllowedRoles = { Roles.Admin, Roles.Reception, Roles.Accountant };

    private readonly UserManager<ApplicationUser> _users;

    public UserService(UserManager<ApplicationUser> users)
    {
        _users = users;
    }

    public async Task<List<UserDto>> GetListAsync(CancellationToken ct)
    {
        var users = await _users.Users
            .AsNoTracking()
            .OrderBy(u => u.FullName)
            .ToListAsync(ct);

        var result = new List<UserDto>();

        foreach (var user in users)
        {
            result.Add(await ToDtoAsync(user));
        }

        return result;
    }

    public async Task<UserDto> CreateAsync(CreateUserDto input, CancellationToken ct)
    {
        var role = input.Role.Trim();

        if (!AllowedRoles.Contains(role))
        {
            throw new BusinessRuleException("INVALID_ROLE", "الدور غير صحيح. الأدوار المسموحة: Admin, Reception, Accountant");
        }

        var email = input.Email.Trim();

        if (await _users.FindByEmailAsync(email) != null)
        {
            throw new BusinessRuleException("EMAIL_EXISTS", "البريد الإلكتروني مستخدم بالفعل");
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = input.FullName.Trim(),
            IsActive = true
        };

        var createResult = await _users.CreateAsync(user, input.Password);

        if (!createResult.Succeeded)
        {
            throw new BusinessRuleException("INVALID_PASSWORD",
                string.Join(" | ", createResult.Errors.Select(e => e.Description)));
        }

        var roleResult = await _users.AddToRoleAsync(user, role);

        if (!roleResult.Succeeded)
        {
            // لو فشل تعيين الدور منسيبش مستخدم من غير دور
            await _users.DeleteAsync(user);
            throw new BusinessRuleException("ROLE_ASSIGN_FAILED", "تعذر تعيين الدور، حاول مرة أخرى");
        }

        return await ToDtoAsync(user);
    }

    public async Task<UserDto> SetActiveAsync(Guid id, bool isActive, Guid currentUserId, CancellationToken ct)
    {
        var user = await _users.FindByIdAsync(id.ToString())
            ?? throw new NotFoundException("المستخدم غير موجود");

        if (!isActive)
        {
            if (user.Id == currentUserId)
            {
                throw new BusinessRuleException("CANNOT_DEACTIVATE_SELF", "لا يمكنك إيقاف حسابك أنت");
            }

            if (await _users.IsInRoleAsync(user, Roles.Admin))
            {
                var admins = await _users.GetUsersInRoleAsync(Roles.Admin);

                if (admins.Count(a => a.IsActive) <= 1)
                {
                    throw new BusinessRuleException("LAST_ADMIN", "لا يمكن إيقاف آخر مدير في النظام");
                }
            }
        }

        user.IsActive = isActive;

        var result = await _users.UpdateAsync(user);

        if (!result.Succeeded)
        {
            throw new BusinessRuleException("UPDATE_FAILED", "تعذر تحديث المستخدم");
        }

        return await ToDtoAsync(user);
    }

    private async Task<UserDto> ToDtoAsync(ApplicationUser user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email ?? string.Empty,
        IsActive = user.IsActive,
        Roles = (await _users.GetRolesAsync(user)).ToList()
    };
}