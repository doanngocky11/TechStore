using TechStore.Models;

namespace TechStore.ViewModels
{
    // ================= DOANH THU THEO THOI GIAN =================

    public class MocDoanhThuViewModel
    {
        public string Nhan { get; set; } = "";

        public decimal DoanhThu { get; set; }

        public int SoDonHang { get; set; }
    }

    // ================= SAN PHAM BAN CHAY =================

    public class ThongKeSanPhamBanChayViewModel
    {
        public int MaSanPham { get; set; }

        public string TenSanPham { get; set; } = "";

        public int SoLuongBan { get; set; }

        public decimal DoanhThu { get; set; }
    }

    // ================= THONG KE DANH MUC =================

    public class ThongKeDanhMucViewModel
    {
        public string TenDanhMuc { get; set; } = "";

        public int SoLuongBan { get; set; }

        public decimal DoanhThu { get; set; }
    }

    // ================= THONG KE TRANG THAI =================

    public class ThongKeTrangThaiViewModel
    {
        public TrangThaiDonHang TrangThai { get; set; }

        public int SoLuong { get; set; }
    }

    // ================= VIEWMODEL CHINH =================

    public class ThongKeViewModel
    {
        public DateTime TuNgay { get; set; }

        public DateTime DenNgay { get; set; }

        public string KieuThongKe { get; set; } = "thang";

        public decimal TongDoanhThu { get; set; }

        public int TongDonHang { get; set; }

        public int DonHangHoanThanh { get; set; }

        public int TongSanPhamBan { get; set; }

        public decimal GiaTriDonTrungBinh { get; set; }

        public List<MocDoanhThuViewModel> DanhSachDoanhThu
        { get; set; } = new();

        public List<ThongKeSanPhamBanChayViewModel> SanPhamBanChay
        { get; set; } = new();

        public List<ThongKeDanhMucViewModel> DanhSachDanhMuc
        { get; set; } = new();

        public List<ThongKeTrangThaiViewModel> DanhSachTrangThai
        { get; set; } = new();
    }
}