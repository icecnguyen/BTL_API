using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using app.Config;
using app.DTOs.Login;
using app.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace app.Services;

public class Login
{
    private readonly app.Repo.Login _repository;
    private readonly JwtOptions _jwtOptions;
    private readonly PasswordHasher<object> _passwordHasher;

    public Login(app.Repo.Login repository, JwtOptions jwtOptions)
    {
        _repository = repository;
        _jwtOptions = jwtOptions;
        _passwordHasher = new PasswordHasher<object>();
    }

    public async Task<Response> LoginAsync(Request request, CancellationToken cancellationToken = default)
    {
        string tenNguoiDung = request.TenNguoiDung.Trim();
        var user = await _repository.FindByUsernameAsync(tenNguoiDung, cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedException("tên người dùng hoặc mật khẩu không đúng.");
        }

        if (!user.TrangThaiHoatDong)
        {
            throw new UnauthorizedException("tài khoản đã bị khóa.");
        }

        var verifyResult = _passwordHasher.VerifyHashedPassword(new object(), user.MatKhau, request.MatKhau);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedException("tên người dùng hoặc mật khẩu không đúng.");
        }

        DateTime expiresAt = DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenMinutes);
        string accessToken = GenerateAccessToken(user, expiresAt);
        string refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        DateTime refreshExpiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenDays);

        await _repository.UpdateRefreshTokenAsync(user.Id, refreshToken, refreshExpiresAt, cancellationToken);

        return new Response
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            Id = user.Id,
            TenNguoiDung = user.TenNguoiDung,
            HoTen = user.HoTen,
            Email = user.Email,
            Sdt = user.Sdt,
            VaiTro = user.VaiTro
        };
    }

    private string GenerateAccessToken(app.Repo.Login.UserRecord user, DateTime expiresAt)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.TenNguoiDung),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.VaiTro)
        };

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
