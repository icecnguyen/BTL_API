using app.DTOs.Invoices;
using Dapper;

namespace app.Repo;

public class Invoices
{
    private readonly Connect _connect;

    public Invoices(Connect connect)
    {
        _connect = connect;
    }

    public sealed class PolicySummary
    {
        public int Id { get; set; }
        public int MaKhachHang { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; } = string.Empty;
    }

    public async Task<(IReadOnlyList<Response> Items, int TotalItems)> GetAllAsync(
        int? maKhachHang,
        int? maHopDong,
        string? trangThai,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            SELECT COUNT(*)
            FROM dbo.invoices AS i
            INNER JOIN dbo.policies AS p ON p.id = i.mahopdong
            INNER JOIN dbo.users AS u ON u.id = p.makhachhang
            WHERE (@MaKhachHang IS NULL OR p.makhachhang = @MaKhachHang)
              AND (@MaHopDong IS NULL OR i.mahopdong = @MaHopDong)
              AND (@TrangThai IS NULL OR i.trangthai = @TrangThai)
              AND (@Search IS NULL OR i.mahoadon LIKE @SearchPattern OR p.mahopdong LIKE @SearchPattern OR u.hoten LIKE @SearchPattern);

            SELECT i.id AS Id,
                   i.mahoadon AS MaHoaDon,
                   i.mahopdong AS MaHopDong,
                   p.mahopdong AS SoHopDong,
                   p.makhachhang AS MaKhachHang,
                   u.hoten AS TenKhachHang,
                   i.sotien AS SoTien,
                   i.hanthanhtoan AS HanThanhToan,
                   i.trangthai AS TrangThai,
                   i.taoluc AS TaoLuc
            FROM dbo.invoices AS i
            INNER JOIN dbo.policies AS p ON p.id = i.mahopdong
            INNER JOIN dbo.users AS u ON u.id = p.makhachhang
            WHERE (@MaKhachHang IS NULL OR p.makhachhang = @MaKhachHang)
              AND (@MaHopDong IS NULL OR i.mahopdong = @MaHopDong)
              AND (@TrangThai IS NULL OR i.trangthai = @TrangThai)
              AND (@Search IS NULL OR i.mahoadon LIKE @SearchPattern OR p.mahopdong LIKE @SearchPattern OR u.hoten LIKE @SearchPattern)
            ORDER BY i.id DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

        string? trimmedSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var parameters = new
        {
            MaKhachHang = maKhachHang,
            MaHopDong = maHopDong,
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
            SELECT i.id AS Id,
                   i.mahoadon AS MaHoaDon,
                   i.mahopdong AS MaHopDong,
                   p.mahopdong AS SoHopDong,
                   p.makhachhang AS MaKhachHang,
                   u.hoten AS TenKhachHang,
                   i.sotien AS SoTien,
                   i.hanthanhtoan AS HanThanhToan,
                   i.trangthai AS TrangThai,
                   i.taoluc AS TaoLuc
            FROM dbo.invoices AS i
            INNER JOIN dbo.policies AS p ON p.id = i.mahopdong
            INNER JOIN dbo.users AS u ON u.id = p.makhachhang
            WHERE i.id = @Id;
            """;

        var command = new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<Response>(command);
    }

    public async Task<PolicySummary?> GetPolicySummaryAsync(int policyId, CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            SELECT id AS Id,
                   makhachhang AS MaKhachHang,
                   tongtien AS TongTien,
                   trangthai AS TrangThai
            FROM dbo.policies
            WHERE id = @PolicyId;
            """;

        var command = new CommandDefinition(sql, new { PolicyId = policyId }, cancellationToken: cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<PolicySummary>(command);
    }

    public async Task<int> CreateAsync(
        string maHoaDon,
        int maHopDong,
        decimal soTien,
        DateTime hanThanhToan,
        CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            INSERT INTO dbo.invoices (mahoadon, mahopdong, sotien, hanthanhtoan, trangthai)
            OUTPUT INSERTED.id
            VALUES (@MaHoaDon, @MaHopDong, @SoTien, @HanThanhToan, 'chuathanhtoan');
            """;

        var command = new CommandDefinition(
            sql,
            new
            {
                MaHoaDon = maHoaDon,
                MaHopDong = maHopDong,
                SoTien = soTien,
                HanThanhToan = hanThanhToan
            },
            cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<int>(command);
    }
}
