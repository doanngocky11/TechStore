using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechStore.Models;

public class ChiTietGioHang
{
    [Key]
    public int MaChiTietGioHang { get; set; }

    public int MaGioHang { get; set; }

    [ForeignKey(nameof(MaGioHang))]
    public GioHang GioHang { get; set; } = null!;

    public int MaSanPham { get; set; }

    [ForeignKey(nameof(MaSanPham))]
    public SanPham SanPham { get; set; } = null!;

    public int SoLuong { get; set; } = 1;
}