namespace app.DTOs.Payments;

public class Response
{
    public int Id { get; set; }
    public int MaHoaDon { get; set; }
    public string SoHoaDon { get; set; } = string.Empty;
    public int MaHopDong { get; set; }
    public string SoHopDong { get; set; } = string.Empty;
    public int MaKhachHang { get; set; }
    public string TenKhachHang { get; set; } = string.Empty;
    public string Pttt { get; set; } = string.Empty;
    public string? MaGiaoDich { get; set; }
    public decimal SoTienDaTra { get; set; }
    public DateTime NgayThanhToan { get; set; }
    public string TrangThai { get; set; } = string.Empty;
}

public class PagedResponse
{
    public IReadOnlyList<Response> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalItems / PageSize) : 0;
}
