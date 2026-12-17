using System.ComponentModel.DataAnnotations;

namespace app.DTOs.Invoices;

public class CreateRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "mã hợp đồng không hợp lệ")]
    public int MaHopDong { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "số tiền phải lớn hơn 0")]
    public decimal? SoTien { get; set; }

    public DateTime? HanThanhToan { get; set; }
}
