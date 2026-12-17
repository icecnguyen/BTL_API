using app.DTOs.Payments;
using Dapper;

namespace app.Repo;

public class Payments
{
    private readonly Connect _connect;

    public Payments(Connect connect)
    {
        _connect = connect;
    }

    public sealed class InvoiceSummary
    {
        public int Id { get; set; }
        public int MaHopDong { get; set; }
        public int MaKhachHang { get; set; }
        public decimal SoTien { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public string TrangThaiHopDong { get; set; } = string.Empty;
    }

    public async Task<(IReadOnlyList<Response> Items, int TotalItems)> GetAllAsync(
        int? maKhachHang,
        int? maHoaDon,
        string? pttt,
        string? trangThai,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            SELECT COUNT(*)
            FROM dbo.payments AS pay
            INNER JOIN dbo.invoices AS i ON i.id = pay.mahoadon
            INNER JOIN dbo.policies AS p ON p.id = i.mahopdong
            INNER JOIN dbo.users AS u ON u.id = p.makhachhang
            WHERE (@MaKhachHang IS NULL OR p.makhachhang = @MaKhachHang)
              AND (@MaHoaDon IS NULL OR pay.mahoadon = @MaHoaDon)
              AND (@Pttt IS NULL OR pay.pttt = @Pttt)
              AND (@TrangThai IS NULL OR pay.trangthai = @TrangThai);

            SELECT pay.id AS Id,
                   pay.mahoadon AS MaHoaDon,
                   i.mahoadon AS SoHoaDon,
                   i.mahopdong AS MaHopDong,
                   p.mahopdong AS SoHopDong,
                   p.makhachhang AS MaKhachHang,
                   u.hoten AS TenKhachHang,
                   pay.pttt AS Pttt,
                   pay.magiaodich AS MaGiaoDich,
                   pay.sotiendatra AS SoTienDaTra,
                   pay.ngaythanhtoan AS NgayThanhToan,
                   pay.trangthai AS TrangThai
            FROM dbo.payments AS pay
            INNER JOIN dbo.invoices AS i ON i.id = pay.mahoadon
            INNER JOIN dbo.policies AS p ON p.id = i.mahopdong
            INNER JOIN dbo.users AS u ON u.id = p.makhachhang
            WHERE (@MaKhachHang IS NULL OR p.makhachhang = @MaKhachHang)
              AND (@MaHoaDon IS NULL OR pay.mahoadon = @MaHoaDon)
              AND (@Pttt IS NULL OR pay.pttt = @Pttt)
              AND (@TrangThai IS NULL OR pay.trangthai = @TrangThai)
            ORDER BY pay.id DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

        var parameters = new
        {
            MaKhachHang = maKhachHang,
            MaHoaDon = maHoaDon,
            Pttt = pttt,
            TrangThai = trangThai,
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
            SELECT pay.id AS Id,
                   pay.mahoadon AS MaHoaDon,
                   i.mahoadon AS SoHoaDon,
                   i.mahopdong AS MaHopDong,
                   p.mahopdong AS SoHopDong,
                   p.makhachhang AS MaKhachHang,
                   u.hoten AS TenKhachHang,
                   pay.pttt AS Pttt,
                   pay.magiaodich AS MaGiaoDich,
                   pay.sotiendatra AS SoTienDaTra,
                   pay.ngaythanhtoan AS NgayThanhToan,
                   pay.trangthai AS TrangThai
            FROM dbo.payments AS pay
            INNER JOIN dbo.invoices AS i ON i.id = pay.mahoadon
            INNER JOIN dbo.policies AS p ON p.id = i.mahopdong
            INNER JOIN dbo.users AS u ON u.id = p.makhachhang
            WHERE pay.id = @Id;
            """;

        var command = new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<Response>(command);
    }

    public async Task<InvoiceSummary?> GetInvoiceSummaryAsync(int invoiceId, CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            SELECT i.id AS Id,
                   i.mahopdong AS MaHopDong,
                   p.makhachhang AS MaKhachHang,
                   i.sotien AS SoTien,
                   i.trangthai AS TrangThai,
                   p.trangthai AS TrangThaiHopDong
            FROM dbo.invoices AS i
            INNER JOIN dbo.policies AS p ON p.id = i.mahopdong
            WHERE i.id = @InvoiceId;
            """;

        var command = new CommandDefinition(sql, new { InvoiceId = invoiceId }, cancellationToken: cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<InvoiceSummary>(command);
    }

    public async Task<bool> ExistsForInvoiceAsync(int invoiceId, CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        const string sql = """
            SELECT COUNT(*)
            FROM dbo.payments
            WHERE mahoadon = @InvoiceId;
            """;

        var command = new CommandDefinition(sql, new { InvoiceId = invoiceId }, cancellationToken: cancellationToken);
        return await connection.ExecuteScalarAsync<int>(command) > 0;
    }

    public async Task<int> CreatePaymentAndActivateAsync(
        int maHoaDon,
        int maHopDong,
        string pttt,
        string maGiaoDich,
        decimal soTienDaTra,
        CancellationToken cancellationToken = default)
    {
        using var connection = _connect.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        try
        {
            const string insertSql = """
                INSERT INTO dbo.payments (mahoadon, pttt, magiaodich, sotiendatra, trangthai)
                OUTPUT INSERTED.id
                VALUES (@MaHoaDon, @Pttt, @MaGiaoDich, @SoTienDaTra, 'thanhcong');
                """;

            int paymentId = await connection.ExecuteScalarAsync<int>(
                new CommandDefinition(
                    insertSql,
                    new
                    {
                        MaHoaDon = maHoaDon,
                        Pttt = pttt,
                        MaGiaoDich = maGiaoDich,
                        SoTienDaTra = soTienDaTra
                    },
                    transaction: transaction,
                    cancellationToken: cancellationToken));

            const string updateInvoiceSql = """
                UPDATE dbo.invoices
                SET trangthai = 'dathanhtoan'
                WHERE id = @MaHoaDon;
                """;

            await connection.ExecuteAsync(
                new CommandDefinition(
                    updateInvoiceSql,
                    new { MaHoaDon = maHoaDon },
                    transaction: transaction,
                    cancellationToken: cancellationToken));

            const string updatePolicySql = """
                UPDATE dbo.policies
                SET trangthai = 'hoatdong',
                    capnhatluc = SYSUTCDATETIME()
                WHERE id = @MaHopDong
                  AND trangthai = 'dangcho';
                """;

            await connection.ExecuteAsync(
                new CommandDefinition(
                    updatePolicySql,
                    new { MaHopDong = maHopDong },
                    transaction: transaction,
                    cancellationToken: cancellationToken));

            transaction.Commit();
            return paymentId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
