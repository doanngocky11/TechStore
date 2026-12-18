using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TechStore.Data;

namespace TechStore.ViewComponents
{
    public class GioHangNavbarViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public GioHangNavbarViewComponent(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Kiem tra dang nhap va vai tro
            if (UserClaimsPrincipal.Identity?.IsAuthenticated != true ||
                !UserClaimsPrincipal.IsInRole("KhachHang"))
            {
                return Content(string.Empty);
            }

            // Lay ma tai khoan
            var ma = UserClaimsPrincipal.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(ma, out int maTaiKhoan))
            {
                return Content(string.Empty);
            }

            // Tinh tong so luong trong gio hang
            int soLuong = await _context.ChiTietGioHang
                .Where(ct =>
                    ct.GioHang.MaTaiKhoan == maTaiKhoan &&
                    ct.GioHang.TaiKhoan.HoatDong)
                .SumAsync(ct => (int?)ct.SoLuong) ?? 0;

            // Truyen so luong sang View
            return View(soLuong);
        }
    }
}