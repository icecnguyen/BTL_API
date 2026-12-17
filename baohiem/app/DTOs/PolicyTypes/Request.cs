using System.ComponentModel.DataAnnotations;

namespace app.DTOs.PolicyTypes;

public class CreateRequest
{
    [Required(ErrorMessage = "mã gói bảo hiểm không được để trống")]
    [StringLength(32, ErrorMessage = "mã gói bảo hiểm tối đa 32 ký tự")]
    public string Ma { get; set; } = string.Empty;

    [Required(ErrorMessage = "tên gói bảo hiểm không được để trống")]
    [StringLength(255, ErrorMessage = "tên gói bảo hiểm tối đa 255 ký tự")]
    public string Ten { get; set; } = string.Empty;

    public string? MoTa { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "phí cơ bản phải lớn hơn 0")]
    public decimal PhiCoBan { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "bồi thường tối đa phải lớn hơn 0")]
    public decimal BoiThuongToiDa { get; set; }

    [Range(1, 1200, ErrorMessage = "thời hạn phải từ 1 đến 1200 tháng")]
    public int ThoiHan { get; set; } = 12;
}

public class UpdateRequest
{
    [Required(ErrorMessage = "mã gói bảo hiểm không được để trống")]
    [StringLength(32, ErrorMessage = "mã gói bảo hiểm tối đa 32 ký tự")]
    public string Ma { get; set; } = string.Empty;

    [Required(ErrorMessage = "tên gói bảo hiểm không được để trống")]
    [StringLength(255, ErrorMessage = "tên gói bảo hiểm tối đa 255 ký tự")]
    public string Ten { get; set; } = string.Empty;

    public string? MoTa { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "phí cơ bản phải lớn hơn 0")]
    public decimal PhiCoBan { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "bồi thường tối đa phải lớn hơn 0")]
    public decimal BoiThuongToiDa { get; set; }

    [Range(1, 1200, ErrorMessage = "thời hạn phải từ 1 đến 1200 tháng")]
    public int ThoiHan { get; set; } = 12;

    public bool TrangThaiHoatDong { get; set; } = true;
}
