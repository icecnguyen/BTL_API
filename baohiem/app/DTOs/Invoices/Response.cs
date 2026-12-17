namespace app.DTOs.Invoices;

public class Response
{
    public int Id { get; set; }
    public string MaHoaDon { get; set; } = string.Empty;
    public int MaHopDong { get; set; }
    public string SoHopDong { get; set; } = string.Empty;
    public int MaKhachHang { get; set; }
    public string TenKhachHang { get; set; } = string.Empty;
    public decimal SoTien { get; set; }
    public DateTime HanThanhToan { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public DateTime TaoLuc { get; set; }
}

public class PagedResponse
{
    public IReadOnlyList<Response> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalItems / PageSize) : 0;
}
