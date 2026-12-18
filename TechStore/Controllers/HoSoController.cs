using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TechStore.Data;
using TechStore.Models;
using TechStore.ViewModels;

namespace TechStore.Controllers
{
    [Authorize(Roles = "KhachHang,QuanTriVien")]
    public class HoSoController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly PasswordHasher<TaiKhoan>
            _passwordHasher = new PasswordHasher<TaiKhoan>();

        public HoSoController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= LAY TAI KHOAN =================

        private async Task<TaiKhoan?> LayTaiKhoan()
        {
            var ma = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(ma, out int maTaiKhoan))
            {
                return null;
            }

            return await _context.TaiKhoan
                .FirstOrDefaultAsync(tk =>
                    tk.MaTaiKhoan == maTaiKhoan &&
                    tk.HoatDong);
        }

        // ================= XEM HO SO =================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var taiKhoan = await LayTaiKhoan();

            if (taiKhoan == null)
            {
                return Forbid();
            }

            var model = new HoSoViewModel
            {
                HoTen = taiKhoan.HoTen,

                Email = taiKhoan.Email,

                SoDienThoai = taiKhoan.SoDienThoai,

                DiaChi = taiKhoan.DiaChi,

                NgayTao = taiKhoan.NgayTao
            };

            return View(model);
        }

        // ================= CAP NHAT HO SO =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            HoSoViewModel model)
        {
            var taiKhoan = await LayTaiKhoan();

            if (taiKhoan == null)
            {
                return Forbid();
            }

            // Lay lai thong tin khong cho phep chinh sua
            model.Email = taiKhoan.Email;
            model.NgayTao = taiKhoan.NgayTao;

            if (string.IsNullOrWhiteSpace(model.HoTen))
            {
                ModelState.AddModelError(
                    nameof(model.HoTen),
                    "Vui lòng nhập họ và tên.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Cap nhat thong tin ca nhan
            taiKhoan.HoTen = model.HoTen.Trim();

            taiKhoan.SoDienThoai =
                string.IsNullOrWhiteSpace(model.SoDienThoai)
                ? null
                : model.SoDienThoai.Trim();

            taiKhoan.DiaChi =
                string.IsNullOrWhiteSpace(model.DiaChi)
                ? null
                : model.DiaChi.Trim();

            await _context.SaveChangesAsync();

            // Cap nhat ten hien thi trong cookie
            var ketQua = await HttpContext.AuthenticateAsync();

            if (ketQua.Succeeded &&
                ketQua.Ticket != null &&
                ketQua.Principal?.Identity is ClaimsIdentity identity)
            {
                var cacClaimTen = identity
                    .FindAll(identity.NameClaimType)
                    .ToList();

                foreach (var claim in cacClaimTen)
                {
                    identity.RemoveClaim(claim);
                }

                identity.AddClaim(
                    new Claim(
                        identity.NameClaimType,
                        taiKhoan.HoTen));

                await HttpContext.SignInAsync(
                    ketQua.Ticket.AuthenticationScheme,
                    ketQua.Principal,
                    ketQua.Properties);
            }

            TempData["ThanhCong"] =
                "Cập nhật thông tin cá nhân thành công.";

            return RedirectToAction("Index");
        }

        // ================= TRANG DOI MAT KHAU =================

        [HttpGet]
        public async Task<IActionResult> DoiMatKhau()
        {
            var taiKhoan = await LayTaiKhoan();

            if (taiKhoan == null)
            {
                return Forbid();
            }

            return View(new DoiMatKhauViewModel());
        }

        // ================= XU LY DOI MAT KHAU =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhau(
            DoiMatKhauViewModel model)
        {
            var taiKhoan = await LayTaiKhoan();

            if (taiKhoan == null)
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Kiem tra mat khau hien tai
            var ketQua = _passwordHasher.VerifyHashedPassword(
                taiKhoan,
                taiKhoan.MatKhauBam,
                model.MatKhauHienTai);

            if (ketQua == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    nameof(model.MatKhauHienTai),
                    "Mật khẩu hiện tại không chính xác.");

                return View(model);
            }

            // Kiem tra mat khau moi
            if (model.MatKhauMoi == model.MatKhauHienTai)
            {
                ModelState.AddModelError(
                    nameof(model.MatKhauMoi),
                    "Mật khẩu mới phải khác mật khẩu hiện tại.");

                return View(model);
            }

            // Bam mat khau moi
            taiKhoan.MatKhauBam =
                _passwordHasher.HashPassword(
                    taiKhoan,
                    model.MatKhauMoi);

            await _context.SaveChangesAsync();

            // Dang xuat phien hien tai
            var phienDangNhap =
                await HttpContext.AuthenticateAsync();

            if (phienDangNhap.Ticket != null)
            {
                await HttpContext.SignOutAsync(
                    phienDangNhap.Ticket.AuthenticationScheme);
            }
            else
            {
                await HttpContext.SignOutAsync();
            }

            TempData["ThanhCong"] =
                "Đổi mật khẩu thành công. Vui lòng đăng nhập lại.";

            return RedirectToAction(
                "DangNhap", "TaiKhoan");
        }
    }
}