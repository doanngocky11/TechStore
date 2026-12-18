using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.Common;
using System.Security.Claims;
using TechStore.Data;
using TechStore.Models;
using TechStore.ViewModels;

namespace TechStore.Controllers
{
    [Authorize(Roles = "KhachHang")]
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

        // ================= HAM HO TRO =================

        private int LayMaTaiKhoan()
        {
            var ma = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            return int.TryParse(ma, out int maTaiKhoan)
                ? maTaiKhoan
                : 0;
        }

        private async Task<TaiKhoan?> LayTaiKhoan()
        {
            int maTaiKhoan = LayMaTaiKhoan();

            return await _context.TaiKhoan
                .FirstOrDefaultAsync(tk =>
                    tk.MaTaiKhoan == maTaiKhoan &&
                    tk.HoatDong);
        }

        private async Task<List<ChiTietGioHang>> LayGioHang(
            int maTaiKhoan)
        {
            return await _context.ChiTietGioHang
                .Include(ct => ct.SanPham)
                    .ThenInclude(sp => sp.DanhMuc)
                .Include(ct => ct.SanPham)
                    .ThenInclude(sp => sp.ThuongHieu)
                .Where(ct =>
                    ct.GioHang.MaTaiKhoan == maTaiKhoan)
                .ToListAsync();
        }

        // ================= XEM TRANG DAT HANG =================

        [HttpGet]
        public async Task<IActionResult> DatHang()
        {
            var taiKhoan = await LayTaiKhoan();

            if (taiKhoan == null)
            {
                return Forbid();
            }

            var danhSach = await LayGioHang(
                taiKhoan.MaTaiKhoan);

            if (danhSach.Count == 0)
            {
                TempData["Loi"] =
                    "Giỏ hàng của bạn đang trống.";

                return RedirectToAction(
                    "Index", "GioHang");
            }

            // Kiem tra trang thai va ton kho san pham

            foreach (var item in danhSach)
            {
                if (!item.SanPham.HoatDong ||
                    !item.SanPham.DanhMuc.HoatDong ||
                    !item.SanPham.ThuongHieu.HoatDong ||
                    item.SoLuong <= 0 ||
                    item.SoLuong > item.SanPham.SoLuong)
                {
                    TempData["Loi"] =
                        $"Sản phẩm {item.SanPham.TenSanPham} không đủ điều kiện đặt hàng.";

                    return RedirectToAction(
                        "Index", "GioHang");
                }
            }

            var model = new DatHangViewModel
            {
                TenNguoiNhan = taiKhoan.HoTen,
                SoDienThoai = taiKhoan.SoDienThoai ?? "",
                DiaChiGiaoHang = taiKhoan.DiaChi ?? "",
                DanhSach = danhSach
            };

            return View(model);
        }

        // ================= XAC NHAN DAT HANG =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatHang(
            DatHangViewModel model)
        {
            try
            {
                // Tao transaction

                await using var giaoDich =
                    await _context.Database
                        .BeginTransactionAsync(
                            IsolationLevel.Serializable);

                var taiKhoan = await LayTaiKhoan();

                if (taiKhoan == null)
                {
                    return Forbid();
                }

                // Lay lai gio hang tu database

                var danhSach = await LayGioHang(
                    taiKhoan.MaTaiKhoan);

                model.DanhSach = danhSach;

                // Kiem tra gio hang

                if (danhSach.Count == 0)
                {
                    TempData["Loi"] =
                        "Giỏ hàng đang trống.";

                    return RedirectToAction(
                        "Index", "GioHang");
                }

                // Kiem tra du lieu nhap vao

                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                // Kiem tra lai trang thai va ton kho

                foreach (var item in danhSach)
                {
                    if (!item.SanPham.HoatDong ||
                        !item.SanPham.DanhMuc.HoatDong ||
                        !item.SanPham.ThuongHieu.HoatDong ||
                        item.SoLuong <= 0 ||
                        item.SoLuong > item.SanPham.SoLuong)
                    {
                        TempData["Loi"] =
                            $"Sản phẩm {item.SanPham.TenSanPham} không đủ điều kiện đặt hàng.";

                        return RedirectToAction(
                            "Index", "GioHang");
                    }
                }

                // Tao don hang moi

                var donHang = new DonHang
                {
                    MaTaiKhoan = taiKhoan.MaTaiKhoan,

                    NgayDat = DateTime.Now,

                    TenNguoiNhan =
                        model.TenNguoiNhan.Trim(),

                    SoDienThoai =
                        model.SoDienThoai.Trim(),

                    DiaChiGiaoHang =
                        model.DiaChiGiaoHang.Trim(),

                    GhiChu = model.GhiChu?.Trim(),

                    TongTien = danhSach.Sum(ct =>
                        ct.SoLuong * ct.SanPham.GiaBan),

                    PhuongThucThanhToan = "COD",

                    TrangThai =
                        TrangThaiDonHang.ChoXacNhan
                };

                _context.DonHang.Add(donHang);

                // Tao chi tiet don hang

                foreach (var item in danhSach)
                {
                    var chiTiet = new ChiTietDonHang
                    {
                        DonHang = donHang,

                        MaSanPham = item.MaSanPham,

                        TenSanPham =
                            item.SanPham.TenSanPham,

                        SoLuong = item.SoLuong,

                        DonGia = item.SanPham.GiaBan
                    };

                    _context.ChiTietDonHang.Add(chiTiet);

                    // Tru ton kho

                    item.SanPham.SoLuong -= item.SoLuong;
                }

                // Lam trong gio hang

                _context.ChiTietGioHang
                    .RemoveRange(danhSach);

                // Luu tat ca thay doi

                await _context.SaveChangesAsync();

                // Xac nhan giao dich thanh cong

                await giaoDich.CommitAsync();

                TempData["ThanhCong"] =
                    "Đặt hàng thành công!";

                return RedirectToAction(
                    "ChiTiet",
                    new { id = donHang.MaDonHang });
            }
            catch (Exception ex)
                when (ex is DbUpdateException ||
                      ex is DbException)
            {
                _logger.LogError(
                    ex,
                    "Loi khi dat hang.");

                TempData["Loi"] =
                    "Không thể tạo đơn hàng. Vui lòng kiểm tra giỏ hàng và thử lại.";

                return RedirectToAction(
                    "Index", "GioHang");
            }
        }

        // ================= LICH SU DON HANG =================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var taiKhoan = await LayTaiKhoan();

            if (taiKhoan == null)
            {
                return Forbid();
            }

            var danhSach = await _context.DonHang
                .AsNoTracking()
                .Include(dh => dh.ChiTietDonHang)
                .Where(dh =>
                    dh.MaTaiKhoan ==
                    taiKhoan.MaTaiKhoan)
                .OrderByDescending(dh => dh.NgayDat)
                .ThenByDescending(dh => dh.MaDonHang)
                .ToListAsync();

            return View(danhSach);
        }

        // ================= CHI TIET DON HANG =================

        [HttpGet]
        public async Task<IActionResult> ChiTiet(int id)
        {
            var taiKhoan = await LayTaiKhoan();

            if (taiKhoan == null)
            {
                return Forbid();
            }

            var donHang = await _context.DonHang
                .AsNoTracking()
                .Include(dh => dh.ChiTietDonHang)
                    .ThenInclude(ct => ct.SanPham)
                .FirstOrDefaultAsync(dh =>
                    dh.MaDonHang == id &&
                    dh.MaTaiKhoan ==
                    taiKhoan.MaTaiKhoan);

            if (donHang == null)
            {
                return NotFound();
            }

            return View(donHang);
        }

        // ================= HUY DON HANG =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Huy(int id)
        {
            try
            {
                // Tao transaction

                await using var giaoDich =
                    await _context.Database
                        .BeginTransactionAsync(
                            IsolationLevel.Serializable);

                var taiKhoan = await LayTaiKhoan();

                if (taiKhoan == null)
                {
                    return Forbid();
                }

                // Tim don hang cua khach hang

                var donHang = await _context.DonHang
                    .Include(dh => dh.ChiTietDonHang)
                        .ThenInclude(ct => ct.SanPham)
                    .FirstOrDefaultAsync(dh =>
                        dh.MaDonHang == id &&
                        dh.MaTaiKhoan ==
                        taiKhoan.MaTaiKhoan);

                if (donHang == null)
                {
                    return NotFound();
                }

                // Chi cho huy don dang cho xac nhan

                if (donHang.TrangThai !=
                    TrangThaiDonHang.ChoXacNhan)
                {
                    TempData["Loi"] =
                        "Đơn hàng này không thể hủy.";

                    return RedirectToAction(
                        "ChiTiet", new { id });
                }

                // Hoan lai ton kho

                foreach (var item in donHang.ChiTietDonHang)
                {
                    if (item.SanPham == null ||
                        item.SoLuong <= 0 ||
                        (long)item.SanPham.SoLuong +
                        item.SoLuong > int.MaxValue)
                    {
                        TempData["Loi"] =
                            "Dữ liệu tồn kho không hợp lệ.";

                        return RedirectToAction(
                            "ChiTiet", new { id });
                    }

                    item.SanPham.SoLuong += item.SoLuong;
                }

                // Cap nhat trang thai

                donHang.TrangThai =
                    TrangThaiDonHang.DaHuy;

                // Luu thay doi

                await _context.SaveChangesAsync();

                await giaoDich.CommitAsync();

                TempData["ThanhCong"] =
                    "Đã hủy đơn hàng thành công.";

                return RedirectToAction(
                    "ChiTiet", new { id });
            }
            catch (Exception ex)
                when (ex is DbUpdateException ||
                      ex is DbException)
            {
                _logger.LogError(
                    ex,
                    "Loi khi huy don hang {MaDonHang}.",
                    id);

                TempData["Loi"] =
                    "Không thể hủy đơn hàng. Vui lòng thử lại.";

                return RedirectToAction(
                    "ChiTiet", new { id });
            }
        }
    }
}