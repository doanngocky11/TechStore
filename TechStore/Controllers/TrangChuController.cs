using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;
using TechStore.ViewModels;

namespace TechStore.Controllers;

public class TrangChuController : Controller
{
    private readonly ApplicationDbContext _context;

    public TrangChuController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var danhMuc = await _context.DanhMuc
            .Where(x => x.HoatDong)
            .OrderBy(x => x.MaDanhMuc)
            .ToListAsync();

        var sanPham = await _context.SanPham
            .Include(x => x.DanhMuc)
            .Include(x => x.ThuongHieu)
            .Where(x => x.HoatDong
                && x.SoLuong > 0
                && x.DanhMuc.HoatDong
                && x.ThuongHieu.HoatDong)
            .OrderByDescending(x => x.MaSanPham)
            .ToListAsync();

        var model = new TrangChuViewModel
        {
            DanhMuc = danhMuc,

            SanPhamNoiBat = sanPham
                .GroupBy(x => x.MaDanhMuc)
                .Select(x => x.First())
                .OrderBy(x => x.MaDanhMuc)
                .Take(8)
                .ToList()
        };

        return View(model);
    }
}