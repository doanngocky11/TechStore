using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TechStore.Data;
using TechStore.Models;
using TechStore.ViewModels;
namespace TechStore.Controllers
{
    [Authorize(Roles = "KhachHang")]
    public class GioHangController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GioHangController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // Lay ma tai khoan dang dang nhap
        private int LayMaTaiKhoan()
        {
            var maTaiKhoan = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            return int.TryParse(maTaiKhoan, out int ma)
                ? ma
                : 0;
        }

        // ================= THEM VAO GIO HANG =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Them(
            int maSanPham,
            int soLuong = 1)
        {
            // Kiem tra tai khoan
            int maTaiKhoan = LayMaTaiKhoan();

            if (maTaiKhoan <= 0)
            {
                return Challenge();
            }

            var taiKhoanHopLe = await _context.TaiKhoan
                .AnyAsync(tk =>
                    tk.MaTaiKhoan == maTaiKhoan &&
                    tk.HoatDong);

            if (!taiKhoanHopLe)
            {
                return Forbid();
            }

            // Lay thong tin san pham
            var sanPham = await _context.SanPham
                .FirstOrDefaultAsync(sp =>
    sp.MaSanPham == maSanPham &&
    sp.HoatDong &&
    sp.DanhMuc.HoatDong &&
    sp.ThuongHieu.HoatDong);

            if (sanPham == null)
            {
                return NotFound();
            }

            // Kiem tra so luong
            if (soLuong <= 0)
            {
                TempData["Loi"] =
                    "Số lượng sản phẩm không hợp lệ.";

                return RedirectToAction(
                    "ChiTiet",
                    "SanPham",
                    new { id = maSanPham });
            }

            // Kiem tra ton kho
            if (soLuong > sanPham.SoLuong)
            {
                TempData["Loi"] =
                    "Số lượng vượt quá tồn kho hiện tại.";

                return RedirectToAction(
                    "ChiTiet",
                    "SanPham",
                    new { id = maSanPham });
            }

            // Tim gio hang cua khach hang
            var gioHang = await _context.GioHang
                .FirstOrDefaultAsync(gh =>
                    gh.MaTaiKhoan == maTaiKhoan);

            ChiTietGioHang? chiTiet = null;

            // Tim san pham trong gio hang
            if (gioHang != null)
            {
                chiTiet = await _context.ChiTietGioHang
                    .FirstOrDefaultAsync(ct =>
                        ct.MaGioHang == gioHang.MaGioHang &&
                        ct.MaSanPham == maSanPham);
            }

            // Neu san pham da co trong gio
            if (chiTiet != null)
            {
                long tongSoLuong =
                    (long)chiTiet.SoLuong + soLuong;

                if (tongSoLuong > sanPham.SoLuong)
                {
                    TempData["Loi"] =
                        "Tổng số lượng trong giỏ hàng vượt quá tồn kho.";

                    return RedirectToAction(
                        "ChiTiet",
                        "SanPham",
                        new { id = maSanPham });
                }

                chiTiet.SoLuong += soLuong;
            }
            else
            {
                // Tu dong tao gio hang neu chua co
                if (gioHang == null)
                {
                    gioHang = new GioHang
                    {
                        MaTaiKhoan = maTaiKhoan,
                        NgayTao = DateTime.Now
                    };

                    _context.GioHang.Add(gioHang);
                }

                // Them san pham moi
                var chiTietMoi = new ChiTietGioHang
                {
                    GioHang = gioHang,
                    MaSanPham = maSanPham,
                    SoLuong = soLuong
                };

                _context.ChiTietGioHang.Add(chiTietMoi);
            }

            // Luu vao MySQL
            await _context.SaveChangesAsync();

            // Thong bao thanh cong
            TempData["ThanhCong"] =
                $"Đã thêm {sanPham.TenSanPham} vào giỏ hàng.";

            return RedirectToAction(
                "ChiTiet",
                "SanPham",
                new { id = maSanPham });
        }
        // ================= XEM GIO HANG =================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int maTaiKhoan = LayMaTaiKhoan();

            if (maTaiKhoan <= 0)
            {
                return Challenge();
            }

            var taiKhoanHopLe = await _context.TaiKhoan
                .AnyAsync(tk =>
                    tk.MaTaiKhoan == maTaiKhoan &&
                    tk.HoatDong);

            if (!taiKhoanHopLe)
            {
                return Forbid();
            }

            // Lay gio hang cua tai khoan hien tai
            var gioHang = await _context.GioHang
                .FirstOrDefaultAsync(gh =>
                    gh.MaTaiKhoan == maTaiKhoan);

            var model = new GioHangViewModel();

            // Neu chua co gio hang
            if (gioHang == null)
            {
                return View(model);
            }

            // Lay danh sach san pham trong gio hang
            model.DanhSach = await _context.ChiTietGioHang
                .Include(ct => ct.SanPham)
                    .ThenInclude(sp => sp.ThuongHieu)
                .Include(ct => ct.SanPham)
                    .ThenInclude(sp => sp.DanhMuc)
                .Where(ct =>
                    ct.MaGioHang == gioHang.MaGioHang)
                .OrderByDescending(ct =>
                    ct.MaChiTietGioHang)
                .ToListAsync();

            return View(model);
        }
        // ================= CAP NHAT SO LUONG =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhat(
            int maChiTietGioHang,
            int thayDoi)
        {
            int maTaiKhoan = LayMaTaiKhoan();

            if (maTaiKhoan <= 0)
            {
                return Challenge();
            }

            // Chi chap nhan tang 1 hoac giam 1
            if (thayDoi != 1 && thayDoi != -1)
            {
                TempData["Loi"] =
                    "Yêu cầu cập nhật không hợp lệ.";

                return RedirectToAction("Index");
            }

            // Tim san pham trong gio hang cua tai khoan
            var chiTiet = await _context.ChiTietGioHang
                .Include(ct => ct.SanPham)
    .ThenInclude(sp => sp.DanhMuc)
.Include(ct => ct.SanPham)
    .ThenInclude(sp => sp.ThuongHieu)
.Include(ct => ct.GioHang)
                    .ThenInclude(gh => gh.TaiKhoan)
                .FirstOrDefaultAsync(ct =>
                    ct.MaChiTietGioHang == maChiTietGioHang &&
                    ct.GioHang.MaTaiKhoan == maTaiKhoan &&
                    ct.GioHang.TaiKhoan.HoatDong);

            if (chiTiet == null)
            {
                return NotFound();
            }

            // Tinh so luong moi
            long soLuongMoi =
                (long)chiTiet.SoLuong + thayDoi;

            // Kiem tra so luong toi thieu
            if (soLuongMoi < 1)
            {
                TempData["Loi"] =
                    "Số lượng tối thiểu là 1 sản phẩm.";

                return RedirectToAction("Index");
            }

            // Kiem tra khi tang so luong
            if (thayDoi > 0)
            {
                if (!chiTiet.SanPham.HoatDong ||
    !chiTiet.SanPham.DanhMuc.HoatDong ||
    !chiTiet.SanPham.ThuongHieu.HoatDong)
                {
                    TempData["Loi"] =
                        "Sản phẩm đã ngừng kinh doanh.";

                    return RedirectToAction("Index");
                }

                if (soLuongMoi > chiTiet.SanPham.SoLuong)
                {
                    TempData["Loi"] =
                        "Số lượng sản phẩm vượt quá tồn kho.";

                    return RedirectToAction("Index");
                }
            }

            // Cap nhat so luong
            chiTiet.SoLuong = (int)soLuongMoi;

            // Luu thay doi
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] =
                "Đã cập nhật số lượng sản phẩm.";

            return RedirectToAction("Index");
        }
        // ================= XOA SAN PHAM =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(
            int maChiTietGioHang)
        {
            int maTaiKhoan = LayMaTaiKhoan();

            if (maTaiKhoan <= 0)
            {
                return Challenge();
            }

            // Tim san pham thuoc gio hang hien tai
            var chiTiet = await _context.ChiTietGioHang
                .Include(ct => ct.SanPham)
                .Include(ct => ct.GioHang)
                    .ThenInclude(gh => gh.TaiKhoan)
                .FirstOrDefaultAsync(ct =>
                    ct.MaChiTietGioHang == maChiTietGioHang &&
                    ct.GioHang.MaTaiKhoan == maTaiKhoan &&
                    ct.GioHang.TaiKhoan.HoatDong);

            if (chiTiet == null)
            {
                return NotFound();
            }

            var tenSanPham = chiTiet.SanPham.TenSanPham;

            // Xoa khoi gio hang
            _context.ChiTietGioHang.Remove(chiTiet);

            await _context.SaveChangesAsync();

            TempData["ThanhCong"] =
                $"Đã xóa {tenSanPham} khỏi giỏ hàng.";

            return RedirectToAction("Index");
        }
    }
}