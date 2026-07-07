using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using UrbanIssue.Application.DTOs;
using UrbanIssue.Application.Interfaces;
using UrbanIssue.Domain.Entities;
using UrbanIssue.Infrastructure.Auth;
using UrbanIssue.Infrastructure.Data;

namespace UrbanIssue.Application.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLower();
        var exists = await _db.Users.AnyAsync(u => u.Email == email);
        if (exists)
        {
            throw new InvalidOperationException("Email đã được đăng ký sử dụng.");
        }

        // Get default Citizen role (seeded in database)
        var citizenRole = await _db.Roles.FirstOrDefaultAsync(r => r.Name == "Citizen");
        if (citizenRole == null)
        {
            // Fallback in case not seeded
            citizenRole = new Role { Id = 3, Name = "Citizen", Description = "Công dân báo cáo sự cố", IsSystem = true };
            _db.Roles.Add(citizenRole);
            await _db.SaveChangesAsync();
        }

        var hashedPassword = PasswordHasher.HashPassword(request.Password);

        var user = new User
        {
            FullName = request.FullName,
            Email = email,
            PasswordHash = hashedPassword,
            PhoneNumber = request.PhoneNumber,
            RoleId = citizenRole.Id,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return await GenerateAuthResponseAsync(user, citizenRole.Name);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLower();
        var user = await _db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null || !user.IsActive)
        {
            throw new InvalidOperationException("Email hoặc mật khẩu không chính xác.");
        }

        var isPasswordValid = PasswordHasher.VerifyPassword(request.Password, user.PasswordHash);
        if (!isPasswordValid)
        {
            throw new InvalidOperationException("Email hoặc mật khẩu không chính xác.");
        }

        var roleName = user.Role?.Name ?? "Citizen";
        return await GenerateAuthResponseAsync(user, roleName);
    }

    public async Task<AuthResponse> RefreshAsync(string refreshToken)
    {
        var token = await _db.RefreshTokens
            .Include(rt => rt.User)
            .ThenInclude(u => u!.Role)
            .FirstOrDefaultAsync(rt => rt.TokenHash == refreshToken);

        if (token == null || token.ExpiresAt < DateTime.UtcNow || token.RevokedAt != null)
        {
            throw new InvalidOperationException("Refresh Token không hợp lệ hoặc đã hết hạn.");
        }

        // Revoke current token
        token.RevokedAt = DateTime.UtcNow;
        _db.RefreshTokens.Update(token);

        var user = token.User ?? throw new InvalidOperationException("User not found for token");
        var roleName = user.Role?.Name ?? "Citizen";

        return await GenerateAuthResponseAsync(user, roleName);
    }

    private async Task<AuthResponse> GenerateAuthResponseAsync(User user, string roleName)
    {
        var accessToken = GenerateAccessToken(user, roleName);
        var refreshToken = GenerateRefreshTokenString();

        var daysStr = _config["Jwt:RefreshTokenDays"];
        var days = int.TryParse(daysStr, out var d) ? d : 7;
        var tokenEntity = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(days),
            CreatedAt = DateTime.UtcNow
        };

        _db.RefreshTokens.Add(tokenEntity);
        await _db.SaveChangesAsync();

        return new AuthResponse(accessToken, refreshToken, user.FullName, roleName);
    }

    private string GenerateAccessToken(User user, string roleName)
    {
        var keyString = _config["Jwt:Key"] ?? throw new InvalidOperationException("JWT Secret Key not configured");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, roleName)
        };

        if (user.DepartmentId.HasValue)
        {
            claims.Add(new Claim("departmentId", user.DepartmentId.Value.ToString()));
        }

        var minutesStr = _config["Jwt:AccessTokenMinutes"];
        var minutes = int.TryParse(minutesStr, out var m) ? m : 30;
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(minutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string GenerateRefreshTokenString()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
}
