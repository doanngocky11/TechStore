using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechStore.Models;

public class ChiTietCauHinhMau
{
    [Key]
    public int MaChiTietCauHinh { get; set; }

    public int MaCauHinh { get; set; }

    [ForeignKey(nameof(MaCauHinh))]
    public CauHinhMau CauHinhMau { get; set; } = null!;

    public int MaSanPham { get; set; }

    [ForeignKey(nameof(MaSanPham))]
    public SanPham SanPham { get; set; } = null!;

    public int SoLuong { get; set; } = 1;
}