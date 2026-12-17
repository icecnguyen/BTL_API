using System.ComponentModel.DataAnnotations;

namespace app.DTOs.Policies;

public class CreateRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "mã loại bảo hiểm không hợp lệ")]
    public int MaLoaiBaoHiem { get; set; }

    public DateTime? NgayBatDau { get; set; }

    public int? MaKhachHang { get; set; }
}

public class UpdateStatusRequest
{
    [Required(ErrorMessage = "trạng thái không được để trống")]
    [StringLength(32, ErrorMessage = "trạng thái tối đa 32 ký tự")]
    public string TrangThai { get; set; } = string.Empty;
}
