using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TechStore.Models;

namespace TechStore.ViewModels
{
    public class DatHangViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên người nhận.")]
        [StringLength(100)]
        public string TenNguoiNhan { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [RegularExpression(
            @"^0[0-9]{9}$",
            ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string SoDienThoai { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng.")]
        [StringLength(200)]
        public string DiaChiGiaoHang { get; set; } = "";

        [StringLength(500)]
        public string? GhiChu { get; set; }

        // Danh sach san pham trong gio hang
        [BindNever]
        public List<ChiTietGioHang> DanhSach { get; set; }
            = new List<ChiTietGioHang>();

        // Tong so luong
        public int TongSoLuong =>
            DanhSach.Sum(ct => ct.SoLuong);

        // Tong tien hang
        public decimal TongTien =>
            DanhSach.Sum(ct =>
                ct.SoLuong * ct.SanPham.GiaBan);

        // Mien phi van chuyen
        public decimal PhiVanChuyen => 0;

        // Tong thanh toan
        public decimal TongThanhToan =>
            TongTien + PhiVanChuyen;
    }
}