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
    public class KhachHangController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KhachHangController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= DANH SACH KHACH HANG =================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? tuKhoa,
            bool? hoatDong)
        {
            var truyVan = TruyVanKhachHang();

            // Tim kiem theo ten, email, so dien thoai

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();

                truyVan = truyVan.Where(x =>
                    x.HoTen.Contains(tuKhoa) ||
                    x.Email.Contains(tuKhoa) ||
                    (x.SoDienThoai != null &&
                     x.SoDienThoai.Contains(tuKhoa)));
            }

            // Loc trang thai tai khoan

            if (hoatDong.HasValue)
            {
                truyVan = truyVan.Where(x =>
                    x.HoatDong == hoatDong.Value);
            }

            var model = new QuanLyKhachHangViewModel
            {
                TuKhoa = tuKhoa,

                HoatDong = hoatDong,

                DanhSachKhachHang = await truyVan
                    .OrderByDescending(x => x.NgayTao)
                    .ToListAsync()
            };

            return View(model);
        }

        // ================= CHI TIET KHACH HANG =================

        [HttpGet]
        public async Task<IActionResult> ChiTiet(int ma)
        {
            var khachHang = await TruyVanKhachHang()
                .FirstOrDefaultAsync(x =>
                    x.MaTaiKhoan == ma);

            if (khachHang == null)
            {
                return NotFound();
            }

            var danhSachDonHang = await _context.DonHang
                .AsNoTracking()
                .Where(x => x.MaTaiKhoan == ma)
                .OrderByDescending(x => x.NgayDat)
                .ToListAsync();

            var model = new ChiTietKhachHangViewModel
            {
                KhachHang = khachHang,

                DanhSachDonHang = danhSachDonHang
            };

            return View(model);
        }

        // ================= KHOA VA MO KHOA =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiTrangThai(
            int ma,
            bool? hoatDong)
        {
            if (!ModelState.IsValid || !hoatDong.HasValue)
            {
                TempData["Loi"] =
                    "Trạng thái tài khoản không hợp lệ.";

                return RedirectToAction(nameof(Index));
            }

            var khachHang = await _context.TaiKhoan
                .FirstOrDefaultAsync(x =>
                    x.MaTaiKhoan == ma &&
                    x.VaiTro == VaiTroTaiKhoan.KhachHang);

            if (khachHang == null)
            {
                return NotFound();
            }

            khachHang.HoatDong = hoatDong.Value;

            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = khachHang.HoatDong
                ? "Đã mở khóa tài khoản khách hàng."
                : "Đã khóa tài khoản khách hàng.";

            return RedirectToAction(
                nameof(ChiTiet),
                new { ma });
        }

        // ================= TRUY VAN KHACH HANG =================

        private IQueryable<ThongTinKhachHangViewModel>
            TruyVanKhachHang()
        {
            return _context.TaiKhoan
                .AsNoTracking()
                .Where(x =>
                    x.VaiTro == VaiTroTaiKhoan.KhachHang)
                .Select(x => new ThongTinKhachHangViewModel
                {
                    MaTaiKhoan = x.MaTaiKhoan,

                    HoTen = x.HoTen,

                    Email = x.Email,

                    SoDienThoai = x.SoDienThoai,

                    DiaChi = x.DiaChi,

                    NgayTao = x.NgayTao,

                    HoatDong = x.HoatDong,

                    TongDonHang = _context.DonHang
                        .Count(d =>
                            d.MaTaiKhoan == x.MaTaiKhoan),

                    DonHangHoanThanh = _context.DonHang
                        .Count(d =>
                            d.MaTaiKhoan == x.MaTaiKhoan &&
                            d.TrangThai ==
                                TrangThaiDonHang.HoanThanh),

                    TongChiTieu = _context.DonHang
                        .Where(d =>
                            d.MaTaiKhoan == x.MaTaiKhoan &&
                            d.TrangThai ==
                                TrangThaiDonHang.HoanThanh)
                        .Sum(d => (decimal?)d.TongTien) ?? 0m
                });
        }
    }
}