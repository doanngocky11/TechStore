using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechStore.Models;

public class ChiTietDonHang
{
    [Key]
    public int MaChiTietDonHang { get; set; }

    public int MaDonHang { get; set; }

    [ForeignKey(nameof(MaDonHang))]
    public DonHang DonHang { get; set; } = null!;

    public int MaSanPham { get; set; }

    [ForeignKey(nameof(MaSanPham))]
    public SanPham SanPham { get; set; } = null!;

    public string TenSanPham { get; set; } = "";

    public int SoLuong { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DonGia { get; set; }

    [NotMapped]
    public decimal ThanhTien => SoLuong * DonGia;
}