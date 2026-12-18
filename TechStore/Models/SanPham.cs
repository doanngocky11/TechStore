using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechStore.Models;

public class SanPham
{
    [Key]
    public int MaSanPham { get; set; }

    [Required, MaxLength(200)]
    public string TenSanPham { get; set; } = "";

    public string? MoTa { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal GiaBan { get; set; }

    public int SoLuong { get; set; }

    public string? HinhAnh { get; set; }

    public int BaoHanh { get; set; }

    public bool HoatDong { get; set; } = true;

    public DateTime NgayTao { get; set; } = DateTime.UtcNow;

    public int MaDanhMuc { get; set; }

    [ForeignKey(nameof(MaDanhMuc))]
    public DanhMuc DanhMuc { get; set; } = null!;

    public int MaThuongHieu { get; set; }

    [ForeignKey(nameof(MaThuongHieu))]
    public ThuongHieu ThuongHieu { get; set; } = null!;

    public ThongSoKyThuat? ThongSoKyThuat { get; set; }
}