namespace app.DTOs.PolicyTypes;

public class Response
{
    public int Id { get; set; }
    public string Ma { get; set; } = string.Empty;
    public string Ten { get; set; } = string.Empty;
    public string? MoTa { get; set; }
    public decimal PhiCoBan { get; set; }
    public decimal BoiThuongToiDa { get; set; }
    public int ThoiHan { get; set; }
    public bool TrangThaiHoatDong { get; set; }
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
