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
    public class SanPhamController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SanPhamController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= DANH SACH =================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? tuKhoa,
            int? maDanhMuc,
            int? maThuongHieu,
            bool? hoatDong)
        {
            var truyVan = _context.SanPham
                .AsNoTracking()
                .Include(x => x.DanhMuc)
                .Include(x => x.ThuongHieu)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();

                truyVan = truyVan.Where(x =>
                    x.TenSanPham.Contains(tuKhoa));
            }

            if (maDanhMuc.HasValue && maDanhMuc > 0)
            {
                truyVan = truyVan.Where(x =>
                    x.MaDanhMuc == maDanhMuc.Value);
            }

            if (maThuongHieu.HasValue && maThuongHieu > 0)
            {
                truyVan = truyVan.Where(x =>
                    x.MaThuongHieu == maThuongHieu.Value);
            }

            if (hoatDong.HasValue)
            {
                truyVan = truyVan.Where(x =>
                    x.HoatDong == hoatDong.Value);
            }

            var model = new QuanLySanPhamViewModel
            {
                TuKhoa = tuKhoa,

                MaDanhMuc = maDanhMuc,

                MaThuongHieu = maThuongHieu,

                HoatDong = hoatDong,

                DanhSachSanPham = await truyVan
                    .OrderByDescending(x => x.MaSanPham)
                    .ToListAsync(),

                DanhSachDanhMuc = await _context.DanhMuc
                    .AsNoTracking()
                    .OrderBy(x => x.TenDanhMuc)
                    .ToListAsync(),

                DanhSachThuongHieu = await _context.ThuongHieu
                    .AsNoTracking()
                    .OrderBy(x => x.TenThuongHieu)
                    .ToListAsync()
            };

            return View(model);
        }

        // ================= THEM SAN PHAM =================

        [HttpGet]
        public async Task<IActionResult> Them()
        {
            var model = new BieuMauSanPhamViewModel
            {
                BaoHanh = 36,

                SoLuong = 0
            };

            await NapDuLieu(model);

            return View("BieuMau", model);
        }

        // ================= SUA SAN PHAM =================

        [HttpGet]
        public async Task<IActionResult> Sua(int ma)
        {
            var sanPham = await _context.SanPham
                .AsNoTracking()
                .Include(x => x.ThongSoKyThuat)
                .FirstOrDefaultAsync(x =>
                    x.MaSanPham == ma);

            if (sanPham == null)
            {
                return NotFound();
            }

            var ts = sanPham.ThongSoKyThuat;

            var model = new BieuMauSanPhamViewModel
            {
                MaSanPham = sanPham.MaSanPham,

                TenSanPham = sanPham.TenSanPham,

                GiaBan = sanPham.GiaBan,

                SoLuong = sanPham.SoLuong,

                SoLuongBanDau = sanPham.SoLuong,

                BaoHanh = sanPham.BaoHanh,

                HinhAnh = sanPham.HinhAnh,

                MoTa = sanPham.MoTa,

                MaDanhMuc = sanPham.MaDanhMuc,

                MaThuongHieu = sanPham.MaThuongHieu,

                Socket = ts?.Socket,

                LoaiRAM = ts?.LoaiRAM,

                KichThuocMainboard = ts?.KichThuocMainboard,

                ChuanKetNoiSSD = ts?.ChuanKetNoiSSD,

                DungLuongGB = ts?.DungLuongGB,

                DienNangTieuThu = ts?.DienNangTieuThu,

                CongSuatNguon = ts?.CongSuatNguon,

                ChieuDaiGPU = ts?.ChieuDaiGPU,

                ChieuDaiGPUToiDa = ts?.ChieuDaiGPUToiDa,

                KichThuocMainboardHoTro =
                    ts?.KichThuocMainboardHoTro,

                SocketHoTro = ts?.SocketHoTro,

                CoDoHoaTichHop = ts?.CoDoHoaTichHop,

                ThongSoKhac = ts?.ThongSoKhac
            };

            await NapDuLieu(model);

            return View("BieuMau", model);
        }

        // ================= LUU SAN PHAM =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Luu(
            BieuMauSanPhamViewModel model)
        {
            SanPham? sanPhamCu = null;

            if (model.MaSanPham > 0)
            {
                sanPhamCu = await _context.SanPham
                    .Include(x => x.DanhMuc)
                    .Include(x => x.ThongSoKyThuat)
                    .FirstOrDefaultAsync(x =>
                        x.MaSanPham == model.MaSanPham);

                if (sanPhamCu == null)
                {
                    return NotFound();
                }
            }

            var danhMuc = await _context.DanhMuc
                .FindAsync(model.MaDanhMuc);

            var thuongHieu = await _context.ThuongHieu
                .FindAsync(model.MaThuongHieu);

            bool seHoatDong =
                sanPhamCu?.HoatDong ?? true;

            // Kiem tra danh muc

            if (danhMuc == null ||
                (seHoatDong && !danhMuc.HoatDong))
            {
                ModelState.AddModelError(
                    nameof(model.MaDanhMuc),
                    "Danh mục không hợp lệ hoặc đã ngừng hoạt động."
                );
            }

            // Kiem tra thuong hieu

            if (thuongHieu == null ||
                (seHoatDong && !thuongHieu.HoatDong))
            {
                ModelState.AddModelError(
                    nameof(model.MaThuongHieu),
                    "Thương hiệu không hợp lệ hoặc đã ngừng hoạt động."
                );
            }

            // Khong thay doi loai linh kien cua san pham cu

            if (sanPhamCu != null &&
                danhMuc != null &&
                sanPhamCu.DanhMuc.Loai != danhMuc.Loai)
            {
                ModelState.AddModelError(
                    nameof(model.MaDanhMuc),
                    "Không thể đổi sang loại linh kiện khác."
                );
            }

            // Kiem tra ten san pham

            var ten = model.TenSanPham?.Trim();

            if (string.IsNullOrWhiteSpace(ten))
            {
                ModelState.AddModelError(
                    nameof(model.TenSanPham),
                    "Tên sản phẩm không được để trống."
                );
            }

            bool trungTen = await _context.SanPham
                .AnyAsync(x =>
                    x.TenSanPham == ten &&
                    x.MaThuongHieu == model.MaThuongHieu &&
                    x.MaSanPham != model.MaSanPham);

            if (trungTen)
            {
                ModelState.AddModelError(
                    nameof(model.TenSanPham),
                    "Sản phẩm này đã tồn tại."
                );
            }

            // Kiem tra hinh anh

            if (!HinhAnhHopLe(model.HinhAnh))
            {
                ModelState.AddModelError(
                    nameof(model.HinhAnh),
                    "Hình ảnh phải là URL HTTP/HTTPS hoặc đường dẫn trong thư mục images."
                );
            }
            if (sanPhamCu != null)
            {
                if (!model.SoLuongBanDau.HasValue)
                {
                    ModelState.AddModelError(
                        nameof(model.SoLuong),
                        "Vui lòng tải lại thông tin sản phẩm."
                    );
                }
                else if (model.SoLuong != model.SoLuongBanDau &&
                         sanPhamCu.SoLuong != model.SoLuongBanDau)
                {
                    ModelState.AddModelError(
                        nameof(model.SoLuong),
                        "Tồn kho đã thay đổi. Vui lòng tải lại trang trước khi cập nhật."
                    );
                }
            }
            if (!ModelState.IsValid)
            {
                await NapDuLieu(model);

                return View("BieuMau", model);
            }

            bool themMoi = sanPhamCu == null;

            var sanPham = sanPhamCu ?? new SanPham
            {
                NgayTao = DateTime.Now,

                HoatDong = true
            };

            // ================= THONG TIN CHUNG =================

            sanPham.TenSanPham = ten!;

            sanPham.GiaBan = model.GiaBan;

            if (themMoi ||
    model.SoLuong != model.SoLuongBanDau)
            {
                sanPham.SoLuong = model.SoLuong;
            }

            sanPham.BaoHanh = model.BaoHanh;

            sanPham.HinhAnh = ChuanHoa(model.HinhAnh);

            sanPham.MoTa = ChuanHoa(model.MoTa);

            sanPham.MaDanhMuc = model.MaDanhMuc;

            sanPham.MaThuongHieu = model.MaThuongHieu;

            // ================= THONG SO KY THUAT =================

            sanPham.ThongSoKyThuat ??=
                new ThongSoKyThuat();

            var ts = sanPham.ThongSoKyThuat;

            ts.Socket = ChuanHoa(model.Socket);

            ts.LoaiRAM = ChuanHoa(model.LoaiRAM);

            ts.KichThuocMainboard =
                ChuanHoa(model.KichThuocMainboard);

            ts.ChuanKetNoiSSD =
                ChuanHoa(model.ChuanKetNoiSSD);

            ts.DungLuongGB = model.DungLuongGB;

            ts.DienNangTieuThu = model.DienNangTieuThu;

            ts.CongSuatNguon = model.CongSuatNguon;

            ts.ChieuDaiGPU = model.ChieuDaiGPU;

            ts.ChieuDaiGPUToiDa = model.ChieuDaiGPUToiDa;

            ts.KichThuocMainboardHoTro =
                ChuanHoa(model.KichThuocMainboardHoTro);

            ts.SocketHoTro = ChuanHoa(model.SocketHoTro);

            ts.CoDoHoaTichHop = model.CoDoHoaTichHop;

            ts.ThongSoKhac = ChuanHoa(model.ThongSoKhac);

            if (themMoi)
            {
                _context.SanPham.Add(sanPham);
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["Loi"] =
                    "Dữ liệu tồn kho vừa thay đổi. Vui lòng mở lại sản phẩm và thử lại.";

                return RedirectToAction(nameof(Index));
            }

            TempData["ThanhCong"] = themMoi
                ? "Thêm sản phẩm thành công."
                : "Cập nhật sản phẩm thành công.";

            return RedirectToAction(nameof(Index));
        }

        // ================= DOI TRANG THAI =================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiTrangThai(int ma)
        {
            var sanPham = await _context.SanPham
                .Include(x => x.DanhMuc)
                .Include(x => x.ThuongHieu)
                .FirstOrDefaultAsync(x =>
                    x.MaSanPham == ma);

            if (sanPham == null)
            {
                return NotFound();
            }

            // Kiem tra truoc khi khoi phuc

            if (!sanPham.HoatDong &&
                (!sanPham.DanhMuc.HoatDong ||
                 !sanPham.ThuongHieu.HoatDong))
            {
                TempData["Loi"] =
                    "Cần khôi phục danh mục và thương hiệu trước.";

                return RedirectToAction(nameof(Index));
            }

            sanPham.HoatDong = !sanPham.HoatDong;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["Loi"] =
                    "Dữ liệu sản phẩm vừa thay đổi. Vui lòng thử lại.";

                return RedirectToAction(nameof(Index));
            }
            TempData["ThanhCong"] = sanPham.HoatDong
                ? "Đã khôi phục sản phẩm."
                : "Đã ngừng hoạt động sản phẩm.";

            return RedirectToAction(nameof(Index));
        }

        // ================= HAM HO TRO =================

        private async Task NapDuLieu(
            BieuMauSanPhamViewModel model)
        {
            model.DanhSachDanhMuc = await _context.DanhMuc
                .AsNoTracking()
                .Where(x =>
                    x.HoatDong ||
                    x.MaDanhMuc == model.MaDanhMuc)
                .OrderBy(x => x.TenDanhMuc)
                .ToListAsync();

            model.DanhSachThuongHieu =
                await _context.ThuongHieu
                .AsNoTracking()
                .Where(x =>
                    x.HoatDong ||
                    x.MaThuongHieu == model.MaThuongHieu)
                .OrderBy(x => x.TenThuongHieu)
                .ToListAsync();
        }

        private static string? ChuanHoa(string? giaTri)
        {
            return string.IsNullOrWhiteSpace(giaTri)
                ? null
                : giaTri.Trim();
        }

        private static bool HinhAnhHopLe(string? hinhAnh)
        {
            if (string.IsNullOrWhiteSpace(hinhAnh))
            {
                return true;
            }

            hinhAnh = hinhAnh.Trim();

            if (hinhAnh.StartsWith("~/images/") ||
                hinhAnh.StartsWith("/images/"))
            {
                return true;
            }

            return Uri.TryCreate(
                hinhAnh,
                UriKind.Absolute,
                out var uri)
                && (uri.Scheme == Uri.UriSchemeHttps ||
                    uri.Scheme == Uri.UriSchemeHttp);
        }
    }
}