using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechStore.Models;

public class DonHang
{
    [Key]
    public int MaDonHang { get; set; }

    public int MaTaiKhoan { get; set; }

    [ForeignKey(nameof(MaTaiKhoan))]
    public TaiKhoan TaiKhoan { get; set; } = null!;

    public DateTime NgayDat { get; set; } = DateTime.UtcNow;

    [Required, MaxLength(100)]
    public string TenNguoiNhan { get; set; } = "";

    [Required, MaxLength(20)]
    public string SoDienThoai { get; set; } = "";

    [Required, MaxLength(500)]
    public string DiaChiGiaoHang { get; set; } = "";

    public string? GhiChu { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TongTien { get; set; }

    public string PhuongThucThanhToan { get; set; } = "COD";

    public TrangThaiDonHang TrangThai { get; set; }
        = TrangThaiDonHang.ChoXacNhan;

    public ICollection<ChiTietDonHang> ChiTietDonHang { get; set; }
        = new List<ChiTietDonHang>();
}