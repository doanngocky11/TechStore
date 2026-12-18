using TechStore.Models;

namespace TechStore.ViewModels
{
    // Doanh thu tung thang
    public class DoanhThuThangViewModel
    {
        public int Thang { get; set; }

        public int Nam { get; set; }

        public decimal DoanhThu { get; set; }
    }

    // San pham ban chay
    public class SanPhamBanChayViewModel
    {
        public int MaSanPham { get; set; }

        public string TenSanPham { get; set; } = "";

        public int SoLuongDaBan { get; set; }

        public decimal DoanhThu { get; set; }
    }

    // ViewModel Dashboard
    public class TongQuanViewModel
    {
        public decimal TongDoanhThu { get; set; }

        public int TongDonHang { get; set; }

        public int TongSanPham { get; set; }

        public int TongKhachHang { get; set; }

        public int DonChoXacNhan { get; set; }

        public int DonDaXacNhan { get; set; }

        public int DonDangGiao { get; set; }

        public int DonHoanThanh { get; set; }

        public int DonDaHuy { get; set; }

        public List<DoanhThuThangViewModel> DoanhThuTheoThang
        { get; set; } = new();

        public List<SanPhamBanChayViewModel> SanPhamBanChay
        { get; set; } = new();

        public List<DonHang> DonHangGanDay
        { get; set; } = new();
    }
}