using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TechStore.Models;

namespace TechStore.ViewModels
{
    // ================= DANH SACH SAN PHAM =================

    public class QuanLySanPhamViewModel
    {
        public string? TuKhoa { get; set; }

        public int? MaDanhMuc { get; set; }

        public int? MaThuongHieu { get; set; }

        public bool? HoatDong { get; set; }

        public List<SanPham> DanhSachSanPham { get; set; }
            = new();

        public List<DanhMuc> DanhSachDanhMuc { get; set; }
            = new();

        public List<ThuongHieu> DanhSachThuongHieu { get; set; }
            = new();
    }

    // ================= THEM VA SUA SAN PHAM =================

    public class BieuMauSanPhamViewModel
    {
        public int MaSanPham { get; set; }
        public int? SoLuongBanDau { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
        [StringLength(200)]
        public string TenSanPham { get; set; } = "";

        [Range(typeof(decimal), "1", "9999999999999999",
            ErrorMessage = "Giá bán phải lớn hơn 0.")]
        public decimal GiaBan { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "Số lượng không được âm.")]
        public int SoLuong { get; set; }

        [Range(0, 120,
            ErrorMessage = "Bảo hành từ 0 đến 120 tháng.")]
        public int BaoHanh { get; set; }

        [StringLength(500)]
        public string? HinhAnh { get; set; }

        public string? MoTa { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Vui lòng chọn danh mục.")]
        public int MaDanhMuc { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Vui lòng chọn thương hiệu.")]
        public int MaThuongHieu { get; set; }

        // ================= THONG SO KY THUAT =================

        [StringLength(50)]
        public string? Socket { get; set; }

        [StringLength(50)]
        public string? LoaiRAM { get; set; }

        [StringLength(50)]
        public string? KichThuocMainboard { get; set; }

        [StringLength(50)]
        public string? ChuanKetNoiSSD { get; set; }

        [Range(1, int.MaxValue)]
        public int? DungLuongGB { get; set; }

        [Range(0, int.MaxValue)]
        public int? DienNangTieuThu { get; set; }

        [Range(1, int.MaxValue)]
        public int? CongSuatNguon { get; set; }

        [Range(1, int.MaxValue)]
        public int? ChieuDaiGPU { get; set; }

        [Range(1, int.MaxValue)]
        public int? ChieuDaiGPUToiDa { get; set; }

        [StringLength(100)]
        public string? KichThuocMainboardHoTro { get; set; }

        [StringLength(100)]
        public string? SocketHoTro { get; set; }

        public bool? CoDoHoaTichHop { get; set; }

        public string? ThongSoKhac { get; set; }

        // ================= DU LIEU DROPDOWN =================

        [BindNever]
        public List<DanhMuc> DanhSachDanhMuc { get; set; }
            = new();

        [BindNever]
        public List<ThuongHieu> DanhSachThuongHieu { get; set; }
            = new();

        public bool DangChinhSua => MaSanPham > 0;
    }
}