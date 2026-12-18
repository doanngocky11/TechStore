using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechStore.Data;
using TechStore.ViewModels;

namespace TechStore.Controllers;

public class SanPhamController : Controller
{
    private readonly ApplicationDbContext _context;

    public SanPhamController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        string? tuKhoa,
        int? maDanhMuc,
        int? maThuongHieu,
        string? sapXep,
        int trang = 1)
    {
        int kichThuocTrang = 12;

        var truyVan = _context.SanPham
            .Include(x => x.DanhMuc)
            .Include(x => x.ThuongHieu)
            .Where(x => x.HoatDong
                && x.DanhMuc.HoatDong
                && x.ThuongHieu.HoatDong)
            .AsQueryable();

        // Tìm kiếm theo tên sản phẩm
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            truyVan = truyVan.Where(x =>
                x.TenSanPham.Contains(tuKhoa.Trim()));
        }

        // Lọc danh mục
        if (maDanhMuc.HasValue)
        {
            truyVan = truyVan.Where(x =>
                x.MaDanhMuc == maDanhMuc.Value);
        }

        // Lọc thương hiệu
        if (maThuongHieu.HasValue)
        {
            truyVan = truyVan.Where(x =>
                x.MaThuongHieu == maThuongHieu.Value);
        }

        // Sắp xếp
        truyVan = sapXep switch
        {
            "gia-tang" => truyVan
                .OrderBy(x => x.GiaBan)
                .ThenBy(x => x.MaSanPham),

            "gia-giam" => truyVan
                .OrderByDescending(x => x.GiaBan)
                .ThenBy(x => x.MaSanPham),

            "ten-az" => truyVan
                .OrderBy(x => x.TenSanPham)
                .ThenBy(x => x.MaSanPham),

            _ => truyVan.OrderByDescending(x => x.MaSanPham)
        };

        int tongSanPham = await truyVan.CountAsync();

        int tongTrang = Math.Max(1,
            (int)Math.Ceiling(
                tongSanPham / (double)kichThuocTrang));

        trang = Math.Clamp(trang, 1, tongTrang);

        var sanPham = await truyVan
            .Skip((trang - 1) * kichThuocTrang)
            .Take(kichThuocTrang)
            .ToListAsync();

        var model = new DanhSachSanPhamViewModel
        {
            SanPham = sanPham,

            DanhMuc = await _context.DanhMuc
                .Where(x => x.HoatDong)
                .ToListAsync(),

            ThuongHieu = await _context.ThuongHieu
                .Where(x => x.HoatDong)
                .ToListAsync(),

            TuKhoa = tuKhoa,
            MaDanhMuc = maDanhMuc,
            MaThuongHieu = maThuongHieu,
            SapXep = sapXep,
            TrangHienTai = trang,
            TongTrang = tongTrang,
            TongSanPham = tongSanPham
        };

        return View(model);
    }
    // GET: SanPham/ChiTiet/1
    [HttpGet]
    public async Task<IActionResult> ChiTiet(int id)
    {
        // Lay thong tin san pham dang xem
        var sanPham = await _context.SanPham
            .Include(sp => sp.DanhMuc)
            .Include(sp => sp.ThuongHieu)
            .Include(sp => sp.ThongSoKyThuat)
            .FirstOrDefaultAsync(sp =>
    sp.MaSanPham == id &&
    sp.HoatDong &&
    sp.DanhMuc.HoatDong &&
    sp.ThuongHieu.HoatDong);

        // Kiem tra san pham ton tai
        if (sanPham == null)
        {
            return NotFound();
        }

        // Lay danh sach san pham lien quan
        var sanPhamLienQuan = await _context.SanPham
            .Include(sp => sp.DanhMuc)
            .Include(sp => sp.ThuongHieu)
            .Where(sp =>
    sp.HoatDong &&
    sp.DanhMuc.HoatDong &&
    sp.ThuongHieu.HoatDong &&
    sp.MaDanhMuc == sanPham.MaDanhMuc &&
    sp.MaSanPham != sanPham.MaSanPham)
            .OrderByDescending(sp => sp.SoLuong > 0)
            .ThenByDescending(sp =>
                sp.MaThuongHieu == sanPham.MaThuongHieu)
            .ThenBy(sp => sp.GiaBan)
            .ThenBy(sp => sp.MaSanPham)
            .Take(4)
            .ToListAsync();

        // Truyen danh sach sang View
        ViewData["SanPhamLienQuan"] = sanPhamLienQuan;

        return View(sanPham);
    }
}