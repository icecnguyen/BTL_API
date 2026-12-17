using System.ComponentModel.DataAnnotations;

namespace app.DTOs.Payments;

public class CreateRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "mã hóa đơn không hợp lệ")]
    public int MaHoaDon { get; set; }

    [Required(ErrorMessage = "phương thức thanh toán không được để trống")]
    [StringLength(64, ErrorMessage = "phương thức thanh toán tối đa 64 ký tự")]
    public string Pttt { get; set; } = string.Empty;

    [StringLength(255, ErrorMessage = "mã giao dịch tối đa 255 ký tự")]
    public string? MaGiaoDich { get; set; }
}
