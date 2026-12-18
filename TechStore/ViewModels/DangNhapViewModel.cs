using System.ComponentModel.DataAnnotations;

namespace TechStore.ViewModels;

public class DangNhapViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    [DataType(DataType.Password)]
    public string MatKhau { get; set; } = "";

    public bool GhiNho { get; set; }

    public string? DuongDanTroVe { get; set; }
}