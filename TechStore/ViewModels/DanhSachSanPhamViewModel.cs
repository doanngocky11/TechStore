using TechStore.Models;

namespace TechStore.ViewModels;

public class DanhSachSanPhamViewModel
{
    public List<SanPham> SanPham { get; set; } = new();

    public List<DanhMuc> DanhMuc { get; set; } = new();

    public List<ThuongHieu> ThuongHieu { get; set; } = new();

    public string? TuKhoa { get; set; }

    public int? MaDanhMuc { get; set; }

    public int? MaThuongHieu { get; set; }

    public string? SapXep { get; set; }

    public int TrangHienTai { get; set; }

    public int TongTrang { get; set; }

    public int TongSanPham { get; set; }
}