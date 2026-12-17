using app.DTOs.Policies;
using Dapper;

namespace app.Repo;

public class Policies
{
    private readonly Connect _connect;

    public Policies(Connect connect)
    {
        _connect = connect;
    }

    public sealed class PolicyTypeSummary
    {
        public int Id { get; set; }
        public decimal PhiCoBan { get; set; }
        public int ThoiHan { get; set; }
        public bool TrangThaiHoatDong { get; set; }
    }

    public async Task<(IReadOnlyList<Response> Items, int TotalItems)> GetAllAsync(
        int? maKhachHang,
        string? trangThai,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            SELECT COUNT(*)
            FROM dbo.policies AS p
            INNER JOIN dbo.users AS u ON u.id = p.makhachhang
            INNER JOIN dbo.policy_types AS pt ON pt.id = p.maloaibaohiem
            WHERE (@MaKhachHang IS NULL OR p.makhachhang = @MaKhachHang)
              AND (@TrangThai IS NULL OR p.trangthai = @TrangThai)
              AND (@Search IS NULL OR p.mahopdong LIKE @SearchPattern OR u.hoten LIKE @SearchPattern OR pt.ten LIKE @SearchPattern);

            SELECT p.id AS Id,
                   p.mahopdong AS MaHopDong,
                   p.makhachhang AS MaKhachHang,
                   u.hoten AS TenKhachHang,
                   p.maloaibaohiem AS MaLoaiBaoHiem,
                   pt.ma AS MaGoiBaoHiem,
                   pt.ten AS TenGoiBaoHiem,
                   p.ngaybatdau AS NgayBatDau,
                   p.ngayketthuc AS NgayKetThuc,
                   p.tongtien AS TongTien,
                   p.trangthai AS TrangThai,
                   p.taoluc AS TaoLuc,
                   p.capnhatluc AS CapNhatLuc
            FROM dbo.policies AS p
            INNER JOIN dbo.users AS u ON u.id = p.makhachhang
            INNER JOIN dbo.policy_types AS pt ON pt.id = p.maloaibaohiem
            WHERE (@MaKhachHang IS NULL OR p.makhachhang = @MaKhachHang)
              AND (@TrangThai IS NULL OR p.trangthai = @TrangThai)
              AND (@Search IS NULL OR p.mahopdong LIKE @SearchPattern OR u.hoten LIKE @SearchPattern OR pt.ten LIKE @SearchPattern)
            ORDER BY p.id DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

        string? trimmedSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var parameters = new
        {
            MaKhachHang = maKhachHang,
            TrangThai = trangThai,
            Search = trimmedSearch,
            SearchPattern = trimmedSearch is null ? null : $"%{trimmedSearch}%",
            Offset = (page - 1) * pageSize,
            PageSize = pageSize
        };

        var command = new CommandDefinition(sql, parameters, cancellationToken: cancellationToken);
        using var multi = await connection.QueryMultipleAsync(command);
        int totalItems = await multi.ReadSingleAsync<int>();
        var items = (await multi.ReadAsync<Response>()).AsList();

        return (items, totalItems);
    }

    public async Task<Response?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            SELECT p.id AS Id,
                   p.mahopdong AS MaHopDong,
                   p.makhachhang AS MaKhachHang,
                   u.hoten AS TenKhachHang,
                   p.maloaibaohiem AS MaLoaiBaoHiem,
                   pt.ma AS MaGoiBaoHiem,
                   pt.ten AS TenGoiBaoHiem,
                   p.ngaybatdau AS NgayBatDau,
                   p.ngayketthuc AS NgayKetThuc,
                   p.tongtien AS TongTien,
                   p.trangthai AS TrangThai,
                   p.taoluc AS TaoLuc,
                   p.capnhatluc AS CapNhatLuc
            FROM dbo.policies AS p
            INNER JOIN dbo.users AS u ON u.id = p.makhachhang
            INNER JOIN dbo.policy_types AS pt ON pt.id = p.maloaibaohiem
            WHERE p.id = @Id;
            """;

        var command = new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<Response>(command);
    }

    public async Task<PolicyTypeSummary?> GetPolicyTypeAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            SELECT id AS Id,
                   phicoban AS PhiCoBan,
                   thoihan AS ThoiHan,
                   trangthaihoatdong AS TrangThaiHoatDong
            FROM dbo.policy_types
            WHERE id = @Id;
            """;

        var command = new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<PolicyTypeSummary>(command);
    }

    public async Task<bool> UserExistsAsync(int userId, CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            SELECT COUNT(*)
            FROM dbo.users
            WHERE id = @UserId;
            """;

        var command = new CommandDefinition(sql, new { UserId = userId }, cancellationToken: cancellationToken);
        return await connection.ExecuteScalarAsync<int>(command) > 0;
    }

    public async Task<int> CreateAsync(
        string maHopDong,
        int maKhachHang,
        int maLoaiBaoHiem,
        DateTime ngayBatDau,
        DateTime ngayKetThuc,
        decimal tongTien,
        CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            INSERT INTO dbo.policies (mahopdong, makhachhang, maloaibaohiem, ngaybatdau, ngayketthuc, tongtien, trangthai)
            OUTPUT INSERTED.id
            VALUES (@MaHopDong, @MaKhachHang, @MaLoaiBaoHiem, @NgayBatDau, @NgayKetThuc, @TongTien, 'dangcho');
            """;

        var command = new CommandDefinition(
            sql,
            new
            {
                MaHopDong = maHopDong,
                MaKhachHang = maKhachHang,
                MaLoaiBaoHiem = maLoaiBaoHiem,
                NgayBatDau = ngayBatDau,
                NgayKetThuc = ngayKetThuc,
                TongTien = tongTien
            },
            cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<int>(command);
    }

    public async Task UpdateStatusAsync(int id, string trangThai, CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            UPDATE dbo.policies
            SET trangthai = @TrangThai,
                capnhatluc = SYSUTCDATETIME()
            WHERE id = @Id;
            """;

        var command = new CommandDefinition(
            sql,
            new { Id = id, TrangThai = trangThai },
            cancellationToken: cancellationToken);

        await connection.ExecuteAsync(command);
    }
}
