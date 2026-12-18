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
    public class ThongKeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ThongKeController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= THONG KE =================

        [HttpGet]
        public async Task<IActionResult> Index(
            DateTime? tuNgay,
            DateTime? denNgay,
            string? kieuThongKe)
        {
            var homNay = DateTime.Today;

            var batDau = (tuNgay ??
                new DateTime(
                    homNay.Year,
                    homNay.Month,
                    1
                ).AddMonths(-5)).Date;

            var ketThuc = (denNgay ?? homNay).Date;

            kieuThongKe = kieuThongKe switch
            {
                "ngay" => "ngay",

                "nam" => "nam",

                _ => "thang"
            };

            // ================= KIEM TRA DU LIEU =================

            if (!ModelState.IsValid ||
                batDau > ketThuc ||
                ketThuc.Year >= 9999)
            {
                TempData["Loi"] =
                    "Khoảng thời gian không hợp lệ.";

                return RedirectToAction(nameof(Index));
            }

            if ((ketThuc - batDau).TotalDays > 1826)
            {
                TempData["Loi"] =
                    "Chỉ hỗ trợ báo cáo trong khoảng tối đa 5 năm.";

                return RedirectToAction(nameof(Index));
            }

            if (kieuThongKe == "ngay" &&
                (ketThuc - batDau).TotalDays > 365)
            {
                TempData["Loi"] =
                    "Thống kê theo ngày chỉ hỗ trợ tối đa 366 ngày.";

                return RedirectToAction(nameof(Index), new
                {
                    tuNgay = batDau,
                    denNgay = ketThuc,
                    kieuThongKe = "thang"
                });
            }

            // Lay den het ngay ket thuc

            var ngayKetThuc = ketThuc.AddDays(1);

            // ================= LAY DON HANG =================

            var danhSachDonHang = await _context.DonHang
                .AsNoTracking()
                .Where(x =>
                    x.NgayDat >= batDau &&
                    x.NgayDat < ngayKetThuc)
                .Select(x => new
                {
                    x.MaDonHang,
                    x.NgayDat,
                    x.TongTien,
                    x.TrangThai
                })
                .ToListAsync();

            // Chi tinh doanh thu don hang da hoan thanh

            var donHangHoanThanh = danhSachDonHang
                .Where(x =>
                    x.TrangThai == TrangThaiDonHang.HoanThanh)
                .ToList();

            var tongDoanhThu = donHangHoanThanh
                .Sum(x => x.TongTien);

            // ================= THONG KE DOANH THU =================

            var duLieuNhom = donHangHoanThanh
                .GroupBy(x =>
                    LayMocThoiGian(
                        x.NgayDat,
                        kieuThongKe))
                .ToDictionary(
                    x => x.Key,
                    x => new
                    {
                        DoanhThu = x.Sum(y => y.TongTien),

                        SoDonHang = x.Count()
                    });

            var danhSachDoanhThu =
                new List<MocDoanhThuViewModel>();

            var moc = LayMocThoiGian(
                batDau,
                kieuThongKe
            );

            while (moc <= ketThuc)
            {
                duLieuNhom.TryGetValue(
                    moc,
                    out var duLieu
                );

                danhSachDoanhThu.Add(
                    new MocDoanhThuViewModel
                    {
                        Nhan = DinhDangMoc(
                            moc,
                            kieuThongKe
                        ),

                        DoanhThu = duLieu?.DoanhThu ?? 0,

                        SoDonHang = duLieu?.SoDonHang ?? 0
                    }
                );

                moc = ChuyenMocTiepTheo(
                    moc,
                    kieuThongKe
                );
            }

            // ================= CHI TIET DON HANG =================

            var truyVanChiTiet = _context.ChiTietDonHang
                .AsNoTracking()
                .Where(x =>
                    x.DonHang.TrangThai ==
                        TrangThaiDonHang.HoanThanh &&
                    x.DonHang.NgayDat >= batDau &&
                    x.DonHang.NgayDat < ngayKetThuc);

            // ================= TOP 10 SAN PHAM =================

            var sanPhamBanChay = await truyVanChiTiet
                .GroupBy(x => new
                {
                    x.MaSanPham,

                    x.SanPham.TenSanPham
                })
                .Select(x => new ThongKeSanPhamBanChayViewModel
                {
                    MaSanPham = x.Key.MaSanPham,

                    TenSanPham = x.Key.TenSanPham,

                    SoLuongBan = x.Sum(y => y.SoLuong),

                    DoanhThu = x.Sum(y =>
                        y.SoLuong * y.DonGia)
                })
                .OrderByDescending(x => x.SoLuongBan)
                .ThenByDescending(x => x.DoanhThu)
                .ThenBy(x => x.MaSanPham)
                .Take(10)
                .ToListAsync();

            // ================= THONG KE DANH MUC =================

            var danhSachDanhMuc = await truyVanChiTiet
                .GroupBy(x =>
                    x.SanPham.DanhMuc.TenDanhMuc)
                .Select(x => new ThongKeDanhMucViewModel
                {
                    TenDanhMuc = x.Key,

                    SoLuongBan = x.Sum(y => y.SoLuong),

                    DoanhThu = x.Sum(y =>
                        y.SoLuong * y.DonGia)
                })
                .OrderByDescending(x => x.SoLuongBan)
                .ToListAsync();

            // ================= THONG KE TRANG THAI =================

            var danhSachTrangThai =
                Enum.GetValues<TrangThaiDonHang>()
                .Select(x => new ThongKeTrangThaiViewModel
                {
                    TrangThai = x,

                    SoLuong = danhSachDonHang.Count(y =>
                        y.TrangThai == x)
                })
                .ToList();

            // ================= VIEWMODEL =================

            var model = new ThongKeViewModel
            {
                TuNgay = batDau,

                DenNgay = ketThuc,

                KieuThongKe = kieuThongKe,

                TongDoanhThu = tongDoanhThu,

                TongDonHang = danhSachDonHang.Count,

                DonHangHoanThanh = donHangHoanThanh.Count,

                TongSanPhamBan = danhSachDanhMuc
                    .Sum(x => x.SoLuongBan),

                GiaTriDonTrungBinh =
                    donHangHoanThanh.Count > 0
                    ? tongDoanhThu / donHangHoanThanh.Count
                    : 0,

                DanhSachDoanhThu = danhSachDoanhThu,

                SanPhamBanChay = sanPhamBanChay,

                DanhSachDanhMuc = danhSachDanhMuc,

                DanhSachTrangThai = danhSachTrangThai
            };

            return View(model);
        }

        // ================= LAY MOC THOI GIAN =================

        private static DateTime LayMocThoiGian(
            DateTime ngay,
            string kieuThongKe)
        {
            return kieuThongKe switch
            {
                "ngay" => ngay.Date,

                "nam" => new DateTime(
                    ngay.Year, 1, 1),

                _ => new DateTime(
                    ngay.Year, ngay.Month, 1)
            };
        }

        // ================= DINH DANG NHAN =================

        private static string DinhDangMoc(
            DateTime ngay,
            string kieuThongKe)
        {
            return kieuThongKe switch
            {
                "ngay" => ngay.ToString("dd/MM/yyyy"),

                "nam" => ngay.ToString("yyyy"),

                _ => ngay.ToString("MM/yyyy")
            };
        }

        // ================= MOC TIEP THEO =================

        private static DateTime ChuyenMocTiepTheo(
            DateTime ngay,
            string kieuThongKe)
        {
            return kieuThongKe switch
            {
                "ngay" => ngay.AddDays(1),

                "nam" => ngay.AddYears(1),

                _ => ngay.AddMonths(1)
            };
        }
    }
}