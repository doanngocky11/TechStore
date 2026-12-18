using TechStore.Models;

namespace TechStore.ViewModels
{
    public class QuanLyDonHangViewModel
    {
        public string? TuKhoa { get; set; }

        public TrangThaiDonHang? TrangThai { get; set; }

        public DateTime? TuNgay { get; set; }

        public DateTime? DenNgay { get; set; }

        public List<DonHang> DanhSachDonHang { get; set; }
            = new();

        // ================= TEN TRANG THAI =================

        public static string TenTrangThai(
            TrangThaiDonHang trangThai)
        {
            return trangThai switch
            {
                TrangThaiDonHang.ChoXacNhan =>
                    "Chờ xác nhận",

                TrangThaiDonHang.DaXacNhan =>
                    "Đã xác nhận",

                TrangThaiDonHang.DangGiao =>
                    "Đang giao",

                TrangThaiDonHang.HoanThanh =>
                    "Hoàn thành",

                TrangThaiDonHang.DaHuy =>
                    "Đã hủy",

                _ => "Không xác định"
            };
        }

        // ================= MAU TRANG THAI =================

        public static string MauTrangThai(
            TrangThaiDonHang trangThai)
        {
            return trangThai switch
            {
                TrangThaiDonHang.ChoXacNhan =>
                    "cho-xac-nhan",

                TrangThaiDonHang.DaXacNhan =>
                    "da-xac-nhan",

                TrangThaiDonHang.DangGiao =>
                    "dang-giao",

                TrangThaiDonHang.HoanThanh =>
                    "hoan-thanh",

                TrangThaiDonHang.DaHuy =>
                    "da-huy",

                _ => ""
            };
        }

        // ================= QUY TAC CHUYEN TRANG THAI =================

        public static bool CoTheChuyen(
            TrangThaiDonHang hienTai,
            TrangThaiDonHang tiepTheo)
        {
            return hienTai switch
            {
                TrangThaiDonHang.ChoXacNhan =>
                    tiepTheo == TrangThaiDonHang.DaXacNhan ||
                    tiepTheo == TrangThaiDonHang.DaHuy,

                TrangThaiDonHang.DaXacNhan =>
                    tiepTheo == TrangThaiDonHang.DangGiao ||
                    tiepTheo == TrangThaiDonHang.DaHuy,

                TrangThaiDonHang.DangGiao =>
                    tiepTheo == TrangThaiDonHang.HoanThanh,

                _ => false
            };
        }
    }
}