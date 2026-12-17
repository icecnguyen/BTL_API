using Dapper;

namespace app.Repo;

public class Login
{
    private readonly Connect _connect;

    public Login(Connect connect)
    {
        _connect = connect;
    }

    public sealed class UserRecord
    {
        public int Id { get; set; }
        public string TenNguoiDung { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string? Sdt { get; set; }
        public string VaiTro { get; set; } = string.Empty;
        public bool TrangThaiHoatDong { get; set; }
    }

    public async Task<UserRecord?> FindByUsernameAsync(string tenNguoiDung, CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            SELECT id AS Id,
                   tennguoidung AS TenNguoiDung,
                   email AS Email,
                   matkhau AS MatKhau,
                   hoten AS HoTen,
                   sdt AS Sdt,
                   vaitro AS VaiTro,
                   trangthaihoatdong AS TrangThaiHoatDong
            FROM dbo.users
            WHERE tennguoidung = @TenNguoiDung;
            """;

        var command = new CommandDefinition(
            sql,
            new { TenNguoiDung = tenNguoiDung },
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<UserRecord>(command);
    }

    public async Task UpdateRefreshTokenAsync(int userId, string refreshToken, DateTime expiresAt, CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            UPDATE dbo.users
            SET refresh_token = @RefreshToken,
                han_refresh_token = @ExpiresAt,
                capnhatluc = SYSUTCDATETIME()
            WHERE id = @UserId;
            """;

        var command = new CommandDefinition(
            sql,
            new
            {
                UserId = userId,
                RefreshToken = refreshToken,
                ExpiresAt = expiresAt
            },
            cancellationToken: cancellationToken);

        await connection.ExecuteAsync(command);
    }
}
