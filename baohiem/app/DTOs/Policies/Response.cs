namespace app.DTOs.Policies;

public class Response
{
    public int Id { get; set; }
    public string MaHopDong { get; set; } = string.Empty;
    public int MaKhachHang { get; set; }
    public string TenKhachHang { get; set; } = string.Empty;
    public int MaLoaiBaoHiem { get; set; }
    public string MaGoiBaoHiem { get; set; } = string.Empty;
    public string TenGoiBaoHiem { get; set; } = string.Empty;
    public DateTime NgayBatDau { get; set; }
    public DateTime NgayKetThuc { get; set; }
    public decimal TongTien { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public DateTime TaoLuc { get; set; }
    public DateTime? CapNhatLuc { get; set; }
}

public class PagedResponse
{
    public IReadOnlyList<Response> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalItems / PageSize) : 0;
}
