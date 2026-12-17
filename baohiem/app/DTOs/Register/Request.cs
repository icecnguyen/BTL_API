using System.ComponentModel.DataAnnotations;

namespace app.DTOs.Register
{
    public class Request
    {
        [Required(ErrorMessage = "tên người dùng ko đc để trống")]
        [StringLength(32, ErrorMessage = "tên người dùng tối đa 32 ký tự")]
        public string TenNguoiDung
        {
            get;
            set;
        } = string.Empty;

        [Required(ErrorMessage = "email không được để trống")]
        [EmailAddress(ErrorMessage = "email không hợp lệ")]
        [StringLength(64, ErrorMessage = "email tối đa 64 ký tự")]
        public string Email
        {
            get;
            set;
        } = string.Empty;

        [Required(ErrorMessage = "mật khẩu không được để trống")]
        [MinLength(8, ErrorMessage = "mật khẩu tối thiểu 8 ký tự")]
        public string MatKhau 
        { 
            get; 
            set; 
        } = string.Empty;

        [Required(ErrorMessage = "họ tên không được để trống")]
        [StringLength(255, ErrorMessage = "họ tên tối đa 255 ký tự")]
        public string HoTen 
        { 
            get; 
            set; 
        } = string.Empty;

        [RegularExpression(@"^[0-9]{10}$",
            ErrorMessage = "sdt phải gồm 10 chữ số")]
        public string? Sdt
        {
            get;
            set; 
        }
    }
}