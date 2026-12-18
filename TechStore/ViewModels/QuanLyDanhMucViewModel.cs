namespace TechStore.ViewModels
{
    public class DongDanhMucViewModel
    {
        public int Ma { get; set; }

        public string Ten { get; set; } = "";

        public string? Loai { get; set; }

        public string? MoTa { get; set; }

        public string? Logo { get; set; }

        public bool HoatDong { get; set; }
    }

    public class QuanLyDanhMucViewModel
    {
        public string TieuDe { get; set; } = "";

        public string Controller { get; set; } = "";

        public bool LaDanhMuc { get; set; }

        public string? TuKhoa { get; set; }

        public int Ma { get; set; }

        public string Ten { get; set; } = "";

        public string? Loai { get; set; }

        public string? MoTa { get; set; }

        public string? Logo { get; set; }

        public bool DangChinhSua => Ma > 0;

        public List<string> DanhSachLoai { get; set; }
            = new();

        public List<DongDanhMucViewModel> DanhSach
        { get; set; } = new();
    }
}