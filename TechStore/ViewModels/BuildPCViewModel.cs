using TechStore.Models;

namespace TechStore.ViewModels
{
    // Linh kien duoc chon
    public class LinhKienBuildViewModel
    {
        public SanPham SanPham { get; set; } = null!;

        public int SoLuong { get; set; } = 1;

        public decimal ThanhTien =>
            SanPham.GiaBan * SoLuong;
    }

    // Ket qua kiem tra tuong thich
    public class KetQuaBuildViewModel
    {
        public List<LinhKienBuildViewModel> DanhSach { get; set; }
            = new();

        public List<string> Loi { get; set; }
            = new();

        public List<string> CanhBao { get; set; }
            = new();

        public decimal TongTien =>
            DanhSach.Sum(x => x.ThanhTien);

        public bool HopLe =>
            DanhSach.Count > 0 &&
            Loi.Count == 0;
    }

    // Cau hinh duoc goi y bang KNN
    public class GoiYCauHinhViewModel
    {
        public int MaCauHinh { get; set; }

        public string TenCauHinh { get; set; } = "";

        public NhuCauSuDung NhuCau { get; set; }

        public decimal NganSachMau { get; set; }

        public double KhoangCach { get; set; }

        public KetQuaBuildViewModel KetQua { get; set; }
            = new();

        public decimal TongTien => KetQua.TongTien;
    }

    // ViewModel chinh cua Build PC
    public class BuildPCViewModel
    {
        public decimal NganSach { get; set; }
            = 20000000;

        public NhuCauSuDung NhuCau { get; set; }
            = NhuCauSuDung.Gaming;

        public List<SanPham> SanPham { get; set; }
            = new();

        public List<int> MaDaChon { get; set; }
            = new();

        public KetQuaBuildViewModel? KetQua { get; set; }

        public List<GoiYCauHinhViewModel> DanhSachGoiY
        { get; set; } = new();

        public bool DaGoiY { get; set; }

        public string? ThongBao { get; set; }
    }
}