using app.DTOs.Register;
using Dapper;
namespace app.Repo
{
    public class Register
    {
        private readonly Connect _connect;
        public Register(Connect connect)
        {
            _connect = connect;
        }
        public async Task<bool> ExistsAsync(string tenNguoiDung, string email, CancellationToken cancellationToken = default)
        {
            using var connection = _connect.CreateConnection();
            const string sql = """
                SELECT COUNT(*)
                FROM dbo.users
                WHERE tennguoidung = @TenNguoiDung
                   OR email = @Email;
                """;
            var command = new CommandDefinition(
                sql,
                new { TenNguoiDung = tenNguoiDung, Email = email },
                cancellationToken: cancellationToken);
            int count = await connection.ExecuteScalarAsync<int>(command);
            return count > 0;
        }
        public async Task<Response> CreateAsync(Request request, string passwordHash, CancellationToken cancellationToken = default)
        {
            using var connection = _connect.CreateConnection();
            const string sql = """
                INSERT INTO dbo.users (tennguoidung, email, matkhau, hoten, sdt, vaitro)
                OUTPUT INSERTED.id AS Id, INSERTED.tennguoidung AS TenNguoiDung, INSERTED.hoten AS HoTen, INSERTED.email AS Email, INSERTED.sdt AS Sdt, INSERTED.vaitro AS VaiTro
                VALUES (@TenNguoiDung, @Email, @PasswordHash, @HoTen, @Sdt, 'customer');
                """;
            var command = new CommandDefinition(
                sql,
                new
                {
                    TenNguoiDung = request.TenNguoiDung,
                    Email = request.Email,
                    PasswordHash = passwordHash,
                    HoTen = request.HoTen,
                    Sdt = request.Sdt
                },
                cancellationToken: cancellationToken);
            return await connection.QuerySingleAsync<Response>(command);
        }
    }
}