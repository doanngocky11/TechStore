using TechStore.Models;

namespace TechStore.ViewModels
{
    public class GioHangViewModel
    {
        public List<ChiTietGioHang> DanhSach { get; set; }
            = new List<ChiTietGioHang>();

        // So loai san pham
        public int SoLoaiSanPham =>
            DanhSach.Count;

        // Tong so luong san pham
        public int TongSoLuong =>
            DanhSach.Sum(ct => ct.SoLuong);

        // Tong tien gio hang
        public decimal TongTien =>
            DanhSach.Sum(ct =>
                ct.SoLuong * ct.SanPham.GiaBan);
    }
}