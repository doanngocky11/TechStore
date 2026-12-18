using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.Common;
using System.Security.Claims;
using TechStore.Data;
using TechStore.Models;
using TechStore.Services;
using TechStore.ViewModels;

namespace TechStore.Controllers
{
    public class BuildPCController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly ILogger<BuildPCController> _logger;

        public BuildPCController(
            ApplicationDbContext context,
            ILogger<BuildPCController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ================= TRUY VAN SAN PHAM =================

        private IQueryable<SanPham> TruyVanSanPham()
        {
            return _context.SanPham
                .AsNoTracking()
                .Include(sp => sp.DanhMuc)
                .Include(sp => sp.ThuongHieu)
                .Include(sp => sp.ThongSoKyThuat);
        }

        // ================= TRUY VAN CAU HINH MAU =================

        private IQueryable<CauHinhMau> TruyVanCauHinh()
        {
            return _context.CauHinhMau
                .AsNoTracking()

                .Include(ch => ch.ChiTietCauHinhMau)
                    .ThenInclude(ct => ct.SanPham)
                        .ThenInclude(sp => sp.DanhMuc)

                .Include(ch => ch.ChiTietCauHinhMau)
                    .ThenInclude(ct => ct.SanPham)
                        .ThenInclude(sp => sp.ThuongHieu)

                .Include(ch => ch.ChiTietCauHinhMau)
                    .ThenInclude(ct => ct.SanPham)
                        .ThenInclude(sp => sp.ThongSoKyThuat);
        }

        // ================= LAY LINH KIEN TU MA =================

        private async Task<KetQuaBuildViewModel> LayLinhKien(
            int[]? maSanPham)
        {
            var ma = (maSanPham ?? Array.Empty<int>())
                .Where(x => x > 0)
                .ToList();

            if (ma.Count > 8 ||
                ma.Count != ma.Distinct().Count())
            {
                return new KetQuaBuildViewModel
                {
                    Loi = new List<string>
                    {
                        "Danh sách linh kiện không hợp lệ."
                    }
                };
            }

            var sanPham = await TruyVanSanPham()
                .Where(sp => ma.Contains(sp.MaSanPham))
                .ToListAsync();

            var danhSach = sanPham
                .Select(sp =>
                    new LinhKienBuildViewModel
                    {
                        SanPham = sp,
                        SoLuong = 1
                    })
                .ToList();

            var ketQua =
                BuildPCService.KiemTra(danhSach);

            if (sanPham.Count != ma.Count)
            {
                ketQua.Loi.Add(
                    "Một số linh kiện không còn tồn tại.");
            }

            return ketQua;
        }

        // ================= TRANG BUILD PC =================

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index(
            decimal nganSach = 20000000,
            NhuCauSuDung nhuCau = NhuCauSuDung.Gaming,
            bool goiY = false,
            bool kiemTra = false,
            int[]? maSanPham = null)
        {
            var model = new BuildPCViewModel
            {
                NganSach = nganSach,

                NhuCau = nhuCau,

                MaDaChon =
                    (maSanPham ?? Array.Empty<int>())
                    .Where(x => x > 0)
                    .ToList(),

                DaGoiY = goiY
            };

            // Danh sach linh kien dang kinh doanh
            model.SanPham = await TruyVanSanPham()
    .Where(sp =>
        sp.HoatDong &&
        sp.DanhMuc.HoatDong &&
        sp.ThuongHieu.HoatDong &&
        sp.SoLuong > 0)
                .OrderBy(sp => sp.GiaBan)
                .ToListAsync();

            // Kiem tra cau hinh thu cong
            if (kiemTra)
            {
                model.KetQua =
                    await LayLinhKien(maSanPham);

                if (nganSach > 0 &&
                    model.KetQua.TongTien > nganSach)
                {
                    model.KetQua.CanhBao.Add(
                        "Cấu hình đang vượt ngân sách đã nhập.");
                }
            }

            // Goi y bang KNN
            if (goiY)
            {
                if (!ModelState.IsValid ||
                    nganSach < 1000000 ||
                    nganSach > 500000000 ||
                    !Enum.IsDefined(
                        typeof(NhuCauSuDung), nhuCau))
                {
                    model.ThongBao =
                        "Vui lòng nhập ngân sách và nhu cầu hợp lệ.";

                    return View(model);
                }

                var danhSachMau =
                    await TruyVanCauHinh()
                        .Where(ch => ch.HoatDong)
                        .ToListAsync();

                model.DanhSachGoiY =
                    BuildPCService.GoiY(
                        danhSachMau,
                        nganSach,
                        nhuCau,
                        3);

                if (model.DanhSachGoiY.Count == 0)
                {
                    model.ThongBao =
                        "Không tìm thấy cấu hình hợp lệ. Vui lòng điều chỉnh ngân sách hoặc nhu cầu.";
                }
            }

            return View(model);
        }

        // ================= THEM CAU HINH VAO GIO HANG =================

        [Authorize(Roles = "KhachHang")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemGio(
            int[]? maSanPham,
            int? maCauHinh)
        {
            try
            {
                await using var giaoDich =
                    await _context.Database
                        .BeginTransactionAsync(
                            IsolationLevel.Serializable);

                // Lay tai khoan
                var ma = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (!int.TryParse(ma, out int maTaiKhoan))
                {
                    return Challenge();
                }

                var taiKhoanHopLe =
                    await _context.TaiKhoan.AnyAsync(tk =>
                        tk.MaTaiKhoan == maTaiKhoan &&
                        tk.HoatDong);

                if (!taiKhoanHopLe)
                {
                    return Forbid();
                }

                KetQuaBuildViewModel ketQua;

                // Neu them cau hinh goi y
                if (maCauHinh.HasValue)
                {
                    var cauHinh =
                        await TruyVanCauHinh()
                            .FirstOrDefaultAsync(ch =>
                                ch.MaCauHinh == maCauHinh &&
                                ch.HoatDong);

                    if (cauHinh == null)
                    {
                        return NotFound();
                    }

                    var danhSach =
                        cauHinh.ChiTietCauHinhMau
                            .GroupBy(ct => ct.MaSanPham)
                            .Select(nhom =>
                                new LinhKienBuildViewModel
                                {
                                    SanPham =
                                        nhom.First().SanPham,

                                    SoLuong =
                                        nhom.Sum(ct => ct.SoLuong)
                                })
                            .ToList();

                    ketQua =
                        BuildPCService.KiemTra(danhSach);
                }
                else
                {
                    // Neu them cau hinh thu cong
                    ketQua =
                        await LayLinhKien(maSanPham);
                }

                // Kiem tra lai tuong thich va ton kho
                if (!ketQua.HopLe)
                {
                    TempData["Loi"] =
                        string.Join(" ", ketQua.Loi);

                    return RedirectToAction("Index");
                }

                // Tim gio hang
                var gioHang = await _context.GioHang
                    .FirstOrDefaultAsync(gh =>
                        gh.MaTaiKhoan == maTaiKhoan);

                var chiTietGio =
                    new List<ChiTietGioHang>();

                if (gioHang != null)
                {
                    chiTietGio =
                        await _context.ChiTietGioHang
                            .Where(ct =>
                                ct.MaGioHang ==
                                gioHang.MaGioHang)
                            .ToListAsync();
                }

                // Kiem tra tong so luong sau khi them
                foreach (var item in ketQua.DanhSach)
                {
                    var chiTiet = chiTietGio
                        .FirstOrDefault(ct =>
                            ct.MaSanPham ==
                            item.SanPham.MaSanPham);

                    long tongSoLuong =
                        (long)(chiTiet?.SoLuong ?? 0)
                        + item.SoLuong;

                    if (tongSoLuong >
                        item.SanPham.SoLuong)
                    {
                        TempData["Loi"] =
                            $"Sản phẩm {item.SanPham.TenSanPham} không đủ số lượng tồn kho.";

                        return RedirectToAction("Index");
                    }
                }

                // Tao gio hang neu chua co
                if (gioHang == null)
                {
                    gioHang = new GioHang
                    {
                        MaTaiKhoan = maTaiKhoan,

                        NgayTao = DateTime.Now
                    };

                    _context.GioHang.Add(gioHang);
                }

                // Them tat ca linh kien
                foreach (var item in ketQua.DanhSach)
                {
                    var chiTiet = chiTietGio
                        .FirstOrDefault(ct =>
                            ct.MaSanPham ==
                            item.SanPham.MaSanPham);

                    if (chiTiet != null)
                    {
                        chiTiet.SoLuong += item.SoLuong;
                    }
                    else
                    {
                        _context.ChiTietGioHang.Add(
                            new ChiTietGioHang
                            {
                                GioHang = gioHang,

                                MaSanPham =
                                    item.SanPham.MaSanPham,

                                SoLuong = item.SoLuong
                            });
                    }
                }

                await _context.SaveChangesAsync();

                await giaoDich.CommitAsync();

                TempData["ThanhCong"] =
                    "Đã thêm toàn bộ cấu hình PC vào giỏ hàng.";

                return RedirectToAction(
                    "Index", "GioHang");
            }
            catch (Exception ex)
                when (ex is DbUpdateException ||
                      ex is DbException)
            {
                _logger.LogError(
                    ex,
                    "Loi khi them cau hinh vao gio hang.");

                TempData["Loi"] =
                    "Không thể thêm cấu hình vào giỏ hàng. Vui lòng thử lại.";

                return RedirectToAction("Index");
            }
        }
    }
}