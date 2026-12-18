using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TechStore.Data;
using TechStore.Models;
using TechStore.ViewModels;

namespace TechStore.Controllers;

public class TaiKhoanController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher<TaiKhoan> _passwordHasher;

    public TaiKhoanController(
        ApplicationDbContext context,
        IPasswordHasher<TaiKhoan> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    // ================= ĐĂNG KÝ =================

    [HttpGet]
    [AllowAnonymous]
    public IActionResult DangKy()
    {
        return View(new DangKyViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DangKy(
        DangKyViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        string email = model.Email.Trim().ToLowerInvariant();

        bool tonTai = await _context.TaiKhoan
            .AnyAsync(x => x.Email == email);

        if (tonTai)
        {
            ModelState.AddModelError(
                nameof(model.Email),
                "Email đã được sử dụng");

            return View(model);
        }

        var taiKhoan = new TaiKhoan
        {
            HoTen = model.HoTen.Trim(),
            Email = email,
            SoDienThoai = model.SoDienThoai,
            VaiTro = VaiTroTaiKhoan.KhachHang,
            HoatDong = true,
            NgayTao = DateTime.UtcNow
        };

        taiKhoan.MatKhauBam =
            _passwordHasher.HashPassword(
                taiKhoan, model.MatKhau);

        _context.TaiKhoan.Add(taiKhoan);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            if (await _context.TaiKhoan
                .AnyAsync(x => x.Email == email))
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Email đã được sử dụng");

                return View(model);
            }

            throw;
        }

        TempData["ThanhCong"] = "Đăng ký tài khoản thành công!";

        return RedirectToAction(nameof(DangNhap));
    }

    // ================= ĐĂNG NHẬP =================

    [HttpGet]
    [AllowAnonymous]
    public IActionResult DangNhap(string? duongDanTroVe)
    {
        return View(new DangNhapViewModel
        {
            DuongDanTroVe = duongDanTroVe
        });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DangNhap(
        DangNhapViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        string email = model.Email.Trim().ToLowerInvariant();

        var taiKhoan = await _context.TaiKhoan
            .FirstOrDefaultAsync(x => x.Email == email);

        if (taiKhoan == null || !taiKhoan.HoatDong)
        {
            ModelState.AddModelError(
                "", "Email hoặc mật khẩu không chính xác");

            return View(model);
        }

        var ketQua = _passwordHasher.VerifyHashedPassword(
            taiKhoan,
            taiKhoan.MatKhauBam,
            model.MatKhau
        );

        if (ketQua == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(
                "", "Email hoặc mật khẩu không chính xác");

            return View(model);
        }

        if (ketQua ==
            PasswordVerificationResult.SuccessRehashNeeded)
        {
            taiKhoan.MatKhauBam =
                _passwordHasher.HashPassword(
                    taiKhoan, model.MatKhau);

            await _context.SaveChangesAsync();
        }

        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                taiKhoan.MaTaiKhoan.ToString()),

            new Claim(
                ClaimTypes.Name,
                taiKhoan.HoTen),

            new Claim(
                ClaimTypes.Email,
                taiKhoan.Email),

            new Claim(
    ClaimTypes.Role,
    taiKhoan.VaiTro.ToString()),

new Claim(
    "PhienMatKhau",
    Convert.ToHexString(
        System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes(
                taiKhoan.MatKhauBam
            )
        )
    )
)
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var properties = new AuthenticationProperties
        {
            IsPersistent = model.GhiNho,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(2)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            properties);
        // Chuyen Admin vao khu vuc quan tri

        if (taiKhoan.VaiTro == VaiTroTaiKhoan.QuanTriVien)
        {
            return RedirectToAction(
                "Index",
                "TongQuan",
                new { area = "Admin" });
        }
        if (!string.IsNullOrEmpty(model.DuongDanTroVe)
            && Url.IsLocalUrl(model.DuongDanTroVe))
        {
            return LocalRedirect(model.DuongDanTroVe);
        }

        return RedirectToAction("Index", "TrangChu");
    }

    // ================= ĐĂNG XUẤT =================

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DangXuat()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("DangNhap");
    }

    // ================= TỪ CHỐI TRUY CẬP =================

    [AllowAnonymous]
    public IActionResult TuChoi()
    {
        return StatusCode(
            403,
            "Bạn không có quyền truy cập chức năng này.");
    }
}