using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechStore.Models;

public class GioHang
{
    [Key]
    public int MaGioHang { get; set; }

    public int MaTaiKhoan { get; set; }

    [ForeignKey(nameof(MaTaiKhoan))]
    public TaiKhoan TaiKhoan { get; set; } = null!;

    public DateTime NgayTao { get; set; } = DateTime.UtcNow;

    public ICollection<ChiTietGioHang> ChiTietGioHang { get; set; }
        = new List<ChiTietGioHang>();
}