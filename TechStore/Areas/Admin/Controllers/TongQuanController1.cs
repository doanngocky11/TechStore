using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;
using TechStore.Models;
using TechStore.ViewModels;

namespace TechStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "QuanTriVien")]
    public class TongQuanController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TongQuanController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new TongQuanViewModel();

            // ================= THONG KE TONG QUAN =================

            // Chi tinh doanh thu don hang hoan thanh
            model.TongDoanhThu =
                await _context.DonHang
                    .Where(dh =>
                        dh.TrangThai ==
                        TrangThaiDonHang.HoanThanh)
                    .SumAsync(dh =>
                        (decimal?)dh.TongTien) ?? 0;

            // Tong don hang
            model.TongDonHang =
                await _context.DonHang.CountAsync();

            // Tong san pham
            model.TongSanPham =
                await _context.SanPham.CountAsync();

            // Tong khach hang
            model.TongKhachHang =
                await _context.TaiKhoan
                    .CountAsync(tk =>
                        tk.VaiTro ==
                        VaiTroTaiKhoan.KhachHang);

            // ================= TRANG THAI DON HANG =================

            model.DonChoXacNhan =
                await _context.DonHang
                    .CountAsync(dh =>
                        dh.TrangThai ==
                        TrangThaiDonHang.ChoXacNhan);

            model.DonDaXacNhan =
                await _context.DonHang
                    .CountAsync(dh =>
                        dh.TrangThai ==
                        TrangThaiDonHang.DaXacNhan);

            model.DonDangGiao =
                await _context.DonHang
                    .CountAsync(dh =>
                        dh.TrangThai ==
                        TrangThaiDonHang.DangGiao);

            model.DonHoanThanh =
                await _context.DonHang
                    .CountAsync(dh =>
                        dh.TrangThai ==
                        TrangThaiDonHang.HoanThanh);

            model.DonDaHuy =
                await _context.DonHang
                    .CountAsync(dh =>
                        dh.TrangThai ==
                        TrangThaiDonHang.DaHuy);

            // ================= DOANH THU 6 THANG =================

            var hienTai = DateTime.Now;

            var dauThang = new DateTime(
                hienTai.Year,
                hienTai.Month,
                1);

            var tuNgay = dauThang.AddMonths(-5);

            var denNgay = dauThang.AddMonths(1);

            var danhSachDoanhThu =
                await _context.DonHang
                    .Where(dh =>
                        dh.TrangThai ==
                        TrangThaiDonHang.HoanThanh &&
                        dh.NgayDat >= tuNgay &&
                        dh.NgayDat < denNgay)
                    .Select(dh => new
                    {
                        dh.NgayDat,
                        dh.TongTien
                    })
                    .ToListAsync();

            for (int i = 0; i < 6; i++)
            {
                var thoiGian = tuNgay.AddMonths(i);

                var doanhThu = danhSachDoanhThu
                    .Where(dh =>
                        dh.NgayDat.Month == thoiGian.Month &&
                        dh.NgayDat.Year == thoiGian.Year)
                    .Sum(dh => dh.TongTien);

                model.DoanhThuTheoThang.Add(
                    new DoanhThuThangViewModel
                    {
                        Thang = thoiGian.Month,

                        Nam = thoiGian.Year,

                        DoanhThu = doanhThu
                    });
            }

            // ================= TOP 5 SAN PHAM BAN CHAY =================

            model.SanPhamBanChay =
                await _context.ChiTietDonHang

                    .Where(ct =>
                        ct.DonHang.TrangThai ==
                        TrangThaiDonHang.HoanThanh)

                    .GroupBy(ct => new
                    {
                        ct.MaSanPham,
                        ct.SanPham.TenSanPham
                    })

                    .Select(nhom =>
                        new SanPhamBanChayViewModel
                        {
                            MaSanPham =
                                nhom.Key.MaSanPham,

                            TenSanPham =
                                nhom.Key.TenSanPham,

                            SoLuongDaBan =
                                nhom.Sum(ct => ct.SoLuong),

                            DoanhThu =
                                nhom.Sum(ct =>
                                    ct.SoLuong * ct.DonGia)
                        })

                    .OrderByDescending(sp =>
                        sp.SoLuongDaBan)

                    .ThenByDescending(sp =>
                        sp.DoanhThu)

                    .Take(5)

                    .ToListAsync();

            // ================= DON HANG GAN DAY =================

            model.DonHangGanDay =
                await _context.DonHang
                    .AsNoTracking()

                    .OrderByDescending(dh =>
                        dh.NgayDat)

                    .ThenByDescending(dh =>
                        dh.MaDonHang)

                    .Take(8)

                    .ToListAsync();

            return View(model);
        }
    }
}