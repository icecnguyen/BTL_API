using System.ComponentModel.DataAnnotations;

namespace app.DTOs.Login;

public class Request
{
    [Required(ErrorMessage = "tên người dùng ko đc để trống")]
    [StringLength(32, ErrorMessage = "tên người dùng tối đa 32 ký tự")]
    public string TenNguoiDung { get; set; } = string.Empty;

    [Required(ErrorMessage = "mật khẩu không được để trống")]
    public string MatKhau { get; set; } = string.Empty;
}
