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
    public class ThuongHieuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ThuongHieuController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= DANH SACH =================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? tuKhoa,
            int? sua)
        {
            var truyVan = _context.ThuongHieu
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();

                truyVan = truyVan.Where(x =>
                    x.TenThuongHieu.Contains(tuKhoa));
            }

            var danhSach = await truyVan
                .OrderBy(x => x.MaThuongHieu)
                .ToListAsync();

            var model = new QuanLyDanhMucViewModel
            {
                TieuDe = "Quản lý thương hiệu",

                Controller = "ThuongHieu",

                LaDanhMuc = false,

                TuKhoa = tuKhoa,

                DanhSach = danhSach.Select(x =>
                    new DongDanhMucViewModel
                    {
                        Ma = x.MaThuongHieu,
                        Ten = x.TenThuongHieu,
                        MoTa = x.MoTa,
                        Logo = x.Logo,
                        HoatDong = x.HoatDong
                    }).ToList()
            };

            if (sua.HasValue)
            {
                var thuongHieu =
                    await _context.ThuongHieu
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.MaThuongHieu == sua.Value);

                if (thuongHieu == null)
                {
                    return NotFound();
                }

                model.Ma = thuongHieu.MaThuongHieu;
                model.Ten = thuongHieu.TenThuongHieu;
                model.MoTa = thuongHieu.MoTa;
                model.Logo = thuongHieu.Logo;
            }

            return View(
                "~/Areas/Admin/Views/Shared/QuanLyDanhMucChung.cshtml",
                model
            );
        }

        // ================= THEM VA SUA =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Luu(
            int ma,
            string? ten,
            string? logo,
            string? moTa)
        {
            ten = ten?.Trim();
            logo = logo?.Trim();

            if (string.IsNullOrWhiteSpace(ten)
                || ten.Length > 100)
            {
                TempData["Loi"] =
                    "Tên thương hiệu phải từ 1 đến 100 ký tự.";

                return QuayLai(ma);
            }

            if (logo != null && logo.Length > 250)
            {
                TempData["Loi"] =
                    "Đường dẫn logo không được vượt quá 250 ký tự.";

                return QuayLai(ma);
            }

            bool trungTen = await _context.ThuongHieu
                .AnyAsync(x =>
                    x.TenThuongHieu == ten
                    && x.MaThuongHieu != ma);

            if (trungTen)
            {
                TempData["Loi"] =
                    "Tên thương hiệu đã tồn tại.";

                return QuayLai(ma);
            }

            ThuongHieu thuongHieu;

            if (ma == 0)
            {
                thuongHieu = new ThuongHieu
                {
                    HoatDong = true
                };

                _context.ThuongHieu.Add(thuongHieu);
            }
            else
            {
                var duLieu = await _context.ThuongHieu
                    .FindAsync(ma);

                if (duLieu == null)
                {
                    return NotFound();
                }

                thuongHieu = duLieu;
            }

            thuongHieu.TenThuongHieu = ten;

            thuongHieu.Logo =
                string.IsNullOrWhiteSpace(logo)
                ? null
                : logo;

            thuongHieu.MoTa = moTa?.Trim();

            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = ma == 0
                ? "Thêm thương hiệu thành công."
                : "Cập nhật thương hiệu thành công.";

            return RedirectToAction(nameof(Index));
        }

        // ================= DOI TRANG THAI =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiTrangThai(
            int ma)
        {
            var thuongHieu = await _context.ThuongHieu
                .FindAsync(ma);

            if (thuongHieu == null)
            {
                return NotFound();
            }

            if (thuongHieu.HoatDong)
            {
                bool coSanPhamHoatDong =
                    await _context.SanPham.AnyAsync(x =>
                        x.MaThuongHieu == ma &&
                        x.HoatDong);

                if (coSanPhamHoatDong)
                {
                    TempData["Loi"] =
                        "Thương hiệu vẫn có sản phẩm đang hoạt động.";

                    return RedirectToAction(nameof(Index));
                }
            }

            thuongHieu.HoatDong =
                !thuongHieu.HoatDong;

            await _context.SaveChangesAsync();

            TempData["ThanhCong"] =
                thuongHieu.HoatDong
                ? "Đã khôi phục thương hiệu."
                : "Đã ngừng hoạt động thương hiệu.";

            return RedirectToAction(nameof(Index));
        }

        // ================= HAM HO TRO =================

        private IActionResult QuayLai(int ma)
        {
            if (ma > 0)
            {
                return RedirectToAction(
                    nameof(Index),
                    new { sua = ma });
            }

            return RedirectToAction(nameof(Index));
        }
    }
}