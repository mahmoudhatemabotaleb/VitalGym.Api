using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using VitalGym.Application.Auth;
using VitalGym.Application.Common;
using VitalGym.Infrastructure.Identity;

namespace VitalGym.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly JwtSettings _jwt;

    public AuthService(UserManager<ApplicationUser> users, IOptions<JwtSettings> jwt)
    {
        _users = users;
        _jwt = jwt.Value;
    }

    public async Task<LoginResultDto> LoginAsync(LoginDto input, CancellationToken ct)
    {
        var user = await _users.FindByEmailAsync(input.Email.Trim());

        // نفس الرسالة في كل الحالات عشان منكشفش هل الإيميل موجود ولا لأ
        if (user == null || !user.IsActive || !await _users.CheckPasswordAsync(user, input.Password))
        {
            throw new UnauthorizedException("البريد الإلكتروني أو كلمة المرور غير صحيحة");
        }

        var roles = (await _users.GetRolesAsync(user)).ToList();
        var expires = DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Name, user.FullName)
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: expires,
            signingCredentials: credentials);

        return new LoginResultDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAtUtc = expires,
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Roles = roles
        };
    }
}