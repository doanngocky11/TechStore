using TechStore.Models;

namespace TechStore.ViewModels
{
    // ================= THONG TIN KHACH HANG =================

    public class ThongTinKhachHangViewModel
    {
        public int MaTaiKhoan { get; set; }

        public string HoTen { get; set; } = "";

        public string Email { get; set; } = "";

        public string? SoDienThoai { get; set; }

        public string? DiaChi { get; set; }

        public DateTime NgayTao { get; set; }

        public bool HoatDong { get; set; }

        public int TongDonHang { get; set; }

        public int DonHangHoanThanh { get; set; }

        public decimal TongChiTieu { get; set; }
    }

    // ================= DANH SACH KHACH HANG =================

    public class QuanLyKhachHangViewModel
    {
        public string? TuKhoa { get; set; }

        public bool? HoatDong { get; set; }

        public List<ThongTinKhachHangViewModel>
            DanhSachKhachHang
        { get; set; } = new();
    }

    // ================= CHI TIET KHACH HANG =================

    public class ChiTietKhachHangViewModel
    {
        public ThongTinKhachHangViewModel KhachHang
        { get; set; } = new();

        public List<DonHang> DanhSachDonHang
        { get; set; } = new();
    }
}