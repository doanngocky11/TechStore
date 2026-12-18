using System.ComponentModel.DataAnnotations;

namespace TechStore.Models;

public class TaiKhoan
{
    [Key]
    public int MaTaiKhoan { get; set; }

    [Required, MaxLength(100)]
    public string HoTen { get; set; } = "";

    [Required, MaxLength(150), EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string MatKhauBam { get; set; } = "";

    [MaxLength(20)]
    public string? SoDienThoai { get; set; }

    public string? DiaChi { get; set; }

    public VaiTroTaiKhoan VaiTro { get; set; }
        = VaiTroTaiKhoan.KhachHang;

    public bool HoatDong { get; set; } = true;

    public DateTime NgayTao { get; set; } = DateTime.UtcNow;
}