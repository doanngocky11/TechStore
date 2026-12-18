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
    public class DanhMucController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DanhMucController(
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
            var truyVan = _context.DanhMuc
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();

                truyVan = truyVan.Where(x =>
                    x.TenDanhMuc.Contains(tuKhoa));
            }

            var danhSach = await truyVan
                .OrderBy(x => x.MaDanhMuc)
                .ToListAsync();

            var danhSachLoai = Enum.GetNames(
                new DanhMuc().Loai.GetType()
            ).ToList();

            var model = new QuanLyDanhMucViewModel
            {
                TieuDe = "Quản lý danh mục",

                Controller = "DanhMuc",

                LaDanhMuc = true,

                TuKhoa = tuKhoa,

                DanhSachLoai = danhSachLoai,

                Loai = danhSachLoai.FirstOrDefault(),

                DanhSach = danhSach.Select(x =>
                    new DongDanhMucViewModel
                    {
                        Ma = x.MaDanhMuc,
                        Ten = x.TenDanhMuc,
                        Loai = x.Loai.ToString(),
                        MoTa = x.MoTa,
                        HoatDong = x.HoatDong
                    }).ToList()
            };

            // Lay thong tin can chinh sua

            if (sua.HasValue)
            {
                var danhMuc = await _context.DanhMuc
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.MaDanhMuc == sua.Value);

                if (danhMuc == null)
                {
                    return NotFound();
                }

                model.Ma = danhMuc.MaDanhMuc;
                model.Ten = danhMuc.TenDanhMuc;
                model.Loai = danhMuc.Loai.ToString();
                model.MoTa = danhMuc.MoTa;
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
            string? loai,
            string? moTa)
        {
            ten = ten?.Trim();

            if (string.IsNullOrWhiteSpace(ten)
                || ten.Length > 100)
            {
                TempData["Loi"] =
                    "Tên danh mục phải từ 1 đến 100 ký tự.";

                return QuayLai(ma);
            }

            bool trungTen = await _context.DanhMuc
                .AnyAsync(x =>
                    x.TenDanhMuc == ten
                    && x.MaDanhMuc != ma);

            if (trungTen)
            {
                TempData["Loi"] =
                    "Tên danh mục đã tồn tại.";

                return QuayLai(ma);
            }

            DanhMuc danhMuc;

            if (ma == 0)
            {
                danhMuc = new DanhMuc();
            }
            else
            {
                var duLieu = await _context.DanhMuc
                    .FindAsync(ma);

                if (duLieu == null)
                {
                    return NotFound();
                }

                danhMuc = duLieu;
            }

            // Kiem tra Enum loai linh kien

            if (!ThuLayLoai(
                loai,
                danhMuc.Loai,
                out var loaiHopLe))
            {
                TempData["Loi"] =
                    "Loại linh kiện không hợp lệ.";

                return QuayLai(ma);
            }

            // Khong doi loai neu da co san pham

            if (ma > 0 &&
                !danhMuc.Loai.Equals(loaiHopLe))
            {
                bool coSanPham = await _context.SanPham
                    .AnyAsync(x => x.MaDanhMuc == ma);

                if (coSanPham)
                {
                    TempData["Loi"] =
                        "Không thể thay đổi loại của danh mục đã có sản phẩm.";

                    return QuayLai(ma);
                }
            }

            danhMuc.TenDanhMuc = ten;
            danhMuc.Loai = loaiHopLe;
            danhMuc.MoTa = moTa?.Trim();

            if (ma == 0)
            {
                danhMuc.HoatDong = true;

                _context.DanhMuc.Add(danhMuc);
            }

            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = ma == 0
                ? "Thêm danh mục thành công."
                : "Cập nhật danh mục thành công.";

            return RedirectToAction(nameof(Index));
        }

        // ================= DOI TRANG THAI =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiTrangThai(
            int ma)
        {
            var danhMuc = await _context.DanhMuc
                .FindAsync(ma);

            if (danhMuc == null)
            {
                return NotFound();
            }

            if (danhMuc.HoatDong)
            {
                bool coSanPhamHoatDong =
                    await _context.SanPham.AnyAsync(x =>
                        x.MaDanhMuc == ma &&
                        x.HoatDong);

                if (coSanPhamHoatDong)
                {
                    TempData["Loi"] =
                        "Danh mục vẫn có sản phẩm đang hoạt động.";

                    return RedirectToAction(nameof(Index));
                }
            }

            danhMuc.HoatDong = !danhMuc.HoatDong;

            await _context.SaveChangesAsync();

            TempData["ThanhCong"] =
                danhMuc.HoatDong
                ? "Đã khôi phục danh mục."
                : "Đã ngừng hoạt động danh mục.";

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

        private static bool ThuLayLoai<T>(
            string? giaTri,
            T loaiHienTai,
            out T ketQua)
            where T : struct, Enum
        {
            return Enum.TryParse(
                giaTri,
                true,
                out ketQua)
                && Enum.IsDefined(ketQua);
        }
    }
}