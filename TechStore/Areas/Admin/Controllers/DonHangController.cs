using System.Data;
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
    public class DonHangController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly ILogger<DonHangController> _logger;

        public DonHangController(
            ApplicationDbContext context,
            ILogger<DonHangController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ================= DANH SACH DON HANG =================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? tuKhoa,
            TrangThaiDonHang? trangThai,
            DateTime? tuNgay,
            DateTime? denNgay)
        {
            var truyVan = _context.DonHang
                .AsNoTracking()
                .Include(x => x.TaiKhoan)
                .AsQueryable();

            // Tim kiem

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();

                if (int.TryParse(
                    tuKhoa.TrimStart('#'),
                    out int maDonHang))
                {
                    truyVan = truyVan.Where(x =>
                        x.MaDonHang == maDonHang ||
                        x.SoDienThoai.Contains(tuKhoa) ||
                        x.TenNguoiNhan.Contains(tuKhoa) ||
                        x.TaiKhoan.HoTen.Contains(tuKhoa));
                }
                else
                {
                    truyVan = truyVan.Where(x =>
                        x.TenNguoiNhan.Contains(tuKhoa) ||
                        x.SoDienThoai.Contains(tuKhoa) ||
                        x.TaiKhoan.HoTen.Contains(tuKhoa));
                }
            }

            // Loc trang thai

            if (trangThai.HasValue)
            {
                truyVan = truyVan.Where(x =>
                    x.TrangThai == trangThai.Value);
            }

            // Loc ngay dat

            if (tuNgay.HasValue)
            {
                var batDau = tuNgay.Value.Date;

                truyVan = truyVan.Where(x =>
                    x.NgayDat >= batDau);
            }

            if (denNgay.HasValue &&
                denNgay.Value.Date < DateTime.MaxValue.Date)
            {
                var ketThuc = denNgay.Value.Date.AddDays(1);

                truyVan = truyVan.Where(x =>
                    x.NgayDat < ketThuc);
            }

            if (tuNgay.HasValue &&
                denNgay.HasValue &&
                tuNgay.Value.Date > denNgay.Value.Date)
            {
                TempData["Loi"] =
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc.";

                return RedirectToAction(nameof(Index));
            }

            var model = new QuanLyDonHangViewModel
            {
                TuKhoa = tuKhoa,

                TrangThai = trangThai,

                TuNgay = tuNgay,

                DenNgay = denNgay,

                DanhSachDonHang = await truyVan
                    .OrderByDescending(x => x.NgayDat)
                    .ThenByDescending(x => x.MaDonHang)
                    .ToListAsync()
            };

            return View(model);
        }

        // ================= CHI TIET DON HANG =================

        [HttpGet]
        public async Task<IActionResult> ChiTiet(int ma)
        {
            var donHang = await _context.DonHang
                .AsNoTracking()
                .Include(x => x.TaiKhoan)
                .Include(x => x.ChiTietDonHang)
                .ThenInclude(x => x.SanPham)
                .FirstOrDefaultAsync(x =>
                    x.MaDonHang == ma);

            if (donHang == null)
            {
                return NotFound();
            }

            return View(donHang);
        }

        // ================= CAP NHAT TRANG THAI =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiTrangThai(
            int ma,
            TrangThaiDonHang? trangThaiMoi)
        {
            if (!ModelState.IsValid ||
                !trangThaiMoi.HasValue ||
                !Enum.IsDefined(trangThaiMoi.Value))
            {
                TempData["Loi"] =
                    "Trạng thái không hợp lệ.";

                return RedirectToAction(
                    nameof(ChiTiet),
                    new { ma });
            }

            // Transaction de bao ve du lieu don hang va ton kho

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable
                );

            try
            {
                var donHang = await _context.DonHang
                    .Include(x => x.ChiTietDonHang)
                    .FirstOrDefaultAsync(x =>
                        x.MaDonHang == ma);

                if (donHang == null)
                {
                    return NotFound();
                }

                // Kiem tra quy tac chuyen trang thai

                if (!QuanLyDonHangViewModel.CoTheChuyen(
                    donHang.TrangThai,
                    trangThaiMoi.Value))
                {
                    TempData["Loi"] =
                        "Không thể chuyển sang trạng thái này.";

                    return RedirectToAction(
                        nameof(ChiTiet),
                        new { ma });
                }

                // ================= HOAN TON KHO KHI HUY =================

                if (trangThaiMoi.Value ==
                    TrangThaiDonHang.DaHuy)
                {
                    var danhSachHoanKho =
                        donHang.ChiTietDonHang
                        .GroupBy(x => x.MaSanPham)
                        .Select(x => new
                        {
                            MaSanPham = x.Key,

                            SoLuong = x.Sum(y => y.SoLuong)
                        })
                        .ToList();

                    foreach (var item in danhSachHoanKho)
                    {
                        var sanPham = await _context.SanPham
                            .FindAsync(item.MaSanPham);

                        if (sanPham == null)
                        {
                            throw new InvalidOperationException(
                                "Không tìm thấy sản phẩm cần hoàn kho."
                            );
                        }

                        sanPham.SoLuong = checked(
                            sanPham.SoLuong + item.SoLuong
                        );
                    }
                }

                // ================= LUU TRANG THAI =================

                donHang.TrangThai = trangThaiMoi.Value;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                TempData["ThanhCong"] =
                    trangThaiMoi.Value == TrangThaiDonHang.DaHuy
                    ? "Đã hủy đơn hàng và hoàn lại tồn kho."
                    : "Cập nhật trạng thái thành công.";
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Lỗi cập nhật đơn hàng {MaDonHang}",
                    ma
                );

                TempData["Loi"] =
                    "Không thể cập nhật đơn hàng. Vui lòng tải lại và thử lại.";
            }

            return RedirectToAction(
                nameof(ChiTiet),
                new { ma });
        }
    }
}