using TechStore.Models;

namespace TechStore.ViewModels;

public class TrangChuViewModel
{
    public List<DanhMuc> DanhMuc { get; set; } = new();

    public List<SanPham> SanPhamNoiBat { get; set; } = new();
}