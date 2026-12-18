using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechStore.Models;

public class ThongSoKyThuat
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int MaSanPham { get; set; }

    [ForeignKey(nameof(MaSanPham))]
    public SanPham SanPham { get; set; } = null!;

    public string? Socket { get; set; }

    public string? LoaiRAM { get; set; }

    public string? KichThuocMainboard { get; set; }

    public string? ChuanKetNoiSSD { get; set; }

    public int? DungLuongGB { get; set; }

    public int? DienNangTieuThu { get; set; }

    public int? CongSuatNguon { get; set; }

    public int? ChieuDaiGPU { get; set; }

    public int? ChieuDaiGPUToiDa { get; set; }

    public string? KichThuocMainboardHoTro { get; set; }

    public string? SocketHoTro { get; set; }

    public bool? CoDoHoaTichHop { get; set; }

    public string? ThongSoKhac { get; set; }
}