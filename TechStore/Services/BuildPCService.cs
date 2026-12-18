using TechStore.Models;
using TechStore.ViewModels;

namespace TechStore.Services
{
    public static class BuildPCService
    {
        // ================= CHUAN HOA DU LIEU =================

        private static string ChuanHoa(string? giaTri)
        {
            var ketQua = (giaTri ?? "")
                .Trim()
                .ToUpperInvariant()
                .Replace(" ", "")
                .Replace("-", "");

            return ketQua switch
            {
                "MICROATX" => "MATX",
                _ => ketQua
            };
        }

        private static bool HoTro(
            string? danhSach,
            string? giaTri)
        {
            if (string.IsNullOrWhiteSpace(danhSach) ||
                string.IsNullOrWhiteSpace(giaTri))
            {
                return false;
            }

            var cacGiaTri = danhSach.Split(
                new[] { ',', ';', '/', '|' },
                StringSplitOptions.RemoveEmptyEntries);

            return cacGiaTri.Any(x =>
                ChuanHoa(x) == ChuanHoa(giaTri));
        }

        private static decimal So(object? giaTri)
        {
            return giaTri == null
                ? 0
                : Convert.ToDecimal(giaTri);
        }

        private static bool HoTroSSD(
            string? mainboard,
            string? ssd)
        {
            var mb = ChuanHoa(mainboard);
            var oCung = ChuanHoa(ssd);

            if (string.IsNullOrEmpty(mb) ||
                string.IsNullOrEmpty(oCung))
            {
                return false;
            }

            if (oCung.Contains("NVME") ||
                oCung.Contains("PCIE"))
            {
                return mb.Contains("NVME") ||
                       mb.Contains("PCIE");
            }

            if (oCung.Contains("SATA"))
            {
                return mb.Contains("SATA");
            }

            return HoTro(mainboard, ssd);
        }

        // ================= KIEM TRA TUONG THICH =================

        public static KetQuaBuildViewModel KiemTra(
            List<LinhKienBuildViewModel> danhSach)
        {
            var ketQua = new KetQuaBuildViewModel
            {
                DanhSach = danhSach
            };

            // Cac loai linh kien bat buoc
            string[] batBuoc =
            {
                "CPU",
                "Mainboard",
                "RAM",
                "SSD",
                "PSU",
                "Case",
                "TanNhiet"
            };

            string[] choPhep =
            {
                "CPU",
                "Mainboard",
                "GPU",
                "RAM",
                "SSD",
                "PSU",
                "Case",
                "TanNhiet"
            };

            // Kiem tra danh muc va ton kho
            foreach (var item in danhSach)
            {
                var loai =
                    item.SanPham.DanhMuc.Loai.ToString();

                if (!choPhep.Contains(loai))
                {
                    ketQua.Loi.Add(
                        $"{item.SanPham.TenSanPham} không thuộc nhóm linh kiện Build PC.");
                }

                if (!item.SanPham.HoatDong ||
    !item.SanPham.DanhMuc.HoatDong ||
    !item.SanPham.ThuongHieu.HoatDong)
                {
                    ketQua.Loi.Add(
                        $"{item.SanPham.TenSanPham} đã ngừng kinh doanh.");
                }

                if (item.SoLuong <= 0 ||
                    item.SoLuong > item.SanPham.SoLuong)
                {
                    ketQua.Loi.Add(
                        $"{item.SanPham.TenSanPham} không đủ tồn kho.");
                }

                if (loai != "RAM" &&
                    loai != "SSD" &&
                    item.SoLuong != 1)
                {
                    ketQua.Loi.Add(
                        $"Số lượng của nhóm {loai} không hợp lệ.");
                }
            }

            // Kiem tra trung loai linh kien
            var cacNhom = danhSach.GroupBy(x =>
                x.SanPham.DanhMuc.Loai.ToString());

            foreach (var nhom in cacNhom)
            {
                if (nhom.Count() > 1)
                {
                    ketQua.Loi.Add(
                        $"Cấu hình chỉ được chọn một mẫu thuộc nhóm {nhom.Key}.");
                }
            }

            // Kiem tra linh kien bat buoc
            foreach (var loai in batBuoc)
            {
                if (!danhSach.Any(x =>
                    x.SanPham.DanhMuc.Loai.ToString() == loai))
                {
                    ketQua.Loi.Add(
                        $"Chưa chọn linh kiện {loai}.");
                }
            }

            // Lay linh kien theo loai
            SanPham? Lay(string loai)
            {
                return danhSach
                    .FirstOrDefault(x =>
                        x.SanPham.DanhMuc.Loai.ToString() == loai)
                    ?.SanPham;
            }

            var cpu = Lay("CPU");
            var mainboard = Lay("Mainboard");
            var gpu = Lay("GPU");
            var ram = Lay("RAM");
            var ssd = Lay("SSD");
            var psu = Lay("PSU");
            var pcCase = Lay("Case");
            var tanNhiet = Lay("TanNhiet");

            var tsCPU = cpu?.ThongSoKyThuat;
            var tsMain = mainboard?.ThongSoKyThuat;
            var tsGPU = gpu?.ThongSoKyThuat;
            var tsRAM = ram?.ThongSoKyThuat;
            var tsSSD = ssd?.ThongSoKyThuat;
            var tsPSU = psu?.ThongSoKyThuat;
            var tsCase = pcCase?.ThongSoKyThuat;
            var tsTanNhiet = tanNhiet?.ThongSoKyThuat;

            // 1. SOCKET CPU VA MAINBOARD

            if (cpu != null && mainboard != null)
            {
                if (string.IsNullOrWhiteSpace(tsCPU?.Socket) ||
                    string.IsNullOrWhiteSpace(tsMain?.Socket))
                {
                    ketQua.CanhBao.Add(
                        "Thiếu dữ liệu socket CPU hoặc mainboard.");
                }
                else if (ChuanHoa(tsCPU.Socket) !=
                         ChuanHoa(tsMain.Socket))
                {
                    ketQua.Loi.Add(
                        $"Socket CPU {tsCPU.Socket} không tương thích với mainboard {tsMain.Socket}.");
                }
            }

            // 2. RAM VA MAINBOARD

            if (ram != null && mainboard != null)
            {
                if (string.IsNullOrWhiteSpace(tsRAM?.LoaiRAM) ||
                    string.IsNullOrWhiteSpace(tsMain?.LoaiRAM))
                {
                    ketQua.CanhBao.Add(
                        "Thiếu thông tin loại RAM hỗ trợ.");
                }
                else if (!HoTro(
                    tsMain.LoaiRAM,
                    tsRAM.LoaiRAM))
                {
                    ketQua.Loi.Add(
                        $"RAM {tsRAM.LoaiRAM} không phù hợp với mainboard {tsMain.LoaiRAM}.");
                }
            }

            // 3. RAM VA CPU

            if (cpu != null && ram != null &&
                !string.IsNullOrWhiteSpace(tsCPU?.LoaiRAM) &&
                !string.IsNullOrWhiteSpace(tsRAM?.LoaiRAM))
            {
                if (!HoTro(
                    tsCPU.LoaiRAM,
                    tsRAM.LoaiRAM))
                {
                    ketQua.Loi.Add(
                        "Loại RAM không được CPU hỗ trợ.");
                }
            }

            // 4. SSD VA MAINBOARD

            if (ssd != null && mainboard != null)
            {
                if (string.IsNullOrWhiteSpace(
                        tsSSD?.ChuanKetNoiSSD) ||
                    string.IsNullOrWhiteSpace(
                        tsMain?.ChuanKetNoiSSD))
                {
                    ketQua.CanhBao.Add(
                        "Thiếu dữ liệu chuẩn kết nối SSD.");
                }
                else if (!HoTroSSD(
                    tsMain.ChuanKetNoiSSD,
                    tsSSD.ChuanKetNoiSSD))
                {
                    ketQua.Loi.Add(
                        "Mainboard không hỗ trợ chuẩn kết nối của SSD.");
                }
            }

            // 5. KIEM TRA KICH THUOC MAINBOARD

            if (mainboard != null && pcCase != null)
            {
                if (string.IsNullOrWhiteSpace(
                        tsMain?.KichThuocMainboard) ||
                    string.IsNullOrWhiteSpace(
                        tsCase?.KichThuocMainboardHoTro))
                {
                    ketQua.CanhBao.Add(
                        "Thiếu dữ liệu kích thước mainboard hoặc case.");
                }
                else if (!HoTro(
                    tsCase.KichThuocMainboardHoTro,
                    tsMain.KichThuocMainboard))
                {
                    ketQua.Loi.Add(
                        "Case không hỗ trợ kích thước mainboard.");
                }
            }

            // 6. KIEM TRA CHIEU DAI GPU

            if (gpu != null && pcCase != null)
            {
                decimal chieuDaiGPU =
                    So(tsGPU?.ChieuDaiGPU);

                decimal toiDa =
                    So(tsCase?.ChieuDaiGPUToiDa);

                if (chieuDaiGPU <= 0 || toiDa <= 0)
                {
                    ketQua.CanhBao.Add(
                        "Thiếu dữ liệu chiều dài GPU hoặc giới hạn của case.");
                }
                else if (chieuDaiGPU > toiDa)
                {
                    ketQua.Loi.Add(
                        "Card đồ họa quá dài so với case.");
                }
            }

            // 7. KIEM TRA TAN NHIET

            if (cpu != null && tanNhiet != null)
            {
                if (string.IsNullOrWhiteSpace(tsCPU?.Socket) ||
                    string.IsNullOrWhiteSpace(
                        tsTanNhiet?.SocketHoTro))
                {
                    ketQua.CanhBao.Add(
                        "Thiếu dữ liệu socket của tản nhiệt.");
                }
                else if (!HoTro(
                    tsTanNhiet.SocketHoTro,
                    tsCPU.Socket))
                {
                    ketQua.Loi.Add(
                        "Tản nhiệt không hỗ trợ socket CPU.");
                }
            }

            // 8. KIEM TRA GPU HOAC DO HOA TICH HOP

            if (cpu != null && gpu == null)
            {
                if (tsCPU?.CoDoHoaTichHop != true)
                {
                    ketQua.Loi.Add(
                        "Cấu hình cần GPU rời vì CPU chưa được xác nhận có đồ họa tích hợp.");
                }
            }

            // 9. KIEM TRA CONG SUAT NGUON

            if (cpu != null && psu != null)
            {
                decimal dienCPU =
                    So(tsCPU?.DienNangTieuThu);

                decimal dienGPU =
                    So(tsGPU?.DienNangTieuThu);

                decimal congSuatNguon =
                    So(tsPSU?.CongSuatNguon);

                if (dienCPU <= 0 ||
                    congSuatNguon <= 0 ||
                    (gpu != null && dienGPU <= 0))
                {
                    ketQua.CanhBao.Add(
                        "Chưa đủ dữ liệu để ước tính công suất nguồn.");
                }
                else
                {
                    // Du phong 60W cho cac linh kien khac
                    // Cong them 25% du phong cong suat

                    decimal congSuatDeXuat =
                        (dienCPU + dienGPU + 60) * 1.25m;

                    if (congSuatNguon < congSuatDeXuat)
                    {
                        ketQua.Loi.Add(
                            $"Nguồn không đủ công suất ước tính. Đề xuất tối thiểu {Math.Ceiling(congSuatDeXuat)}W.");
                    }
                }
            }

            ketQua.CanhBao.Add(
                "Kết quả dựa trên dữ liệu hiện có; chưa kiểm tra toàn bộ giới hạn vật lý, BIOS và đầu nối thực tế.");

            return ketQua;
        }

        // ================= THUAT TOAN KNN =================

        public static List<GoiYCauHinhViewModel> GoiY(
            List<CauHinhMau> danhSachMau,
            decimal nganSach,
            NhuCauSuDung nhuCau,
            int k = 3)
        {
            var danhSachKetQua =
                new List<GoiYCauHinhViewModel>();

            if (danhSachMau.Count == 0 ||
                nganSach <= 0)
            {
                return danhSachKetQua;
            }

            // Chuan hoa ngan sach
            decimal min =
                danhSachMau.Min(x => x.NganSach);

            decimal max =
                danhSachMau.Max(x => x.NganSach);

            double khoangNganSach =
                Math.Max(1, (double)(max - min));

            foreach (var mau in danhSachMau)
            {
                if (!mau.HoatDong)
                {
                    continue;
                }

                double dNganSach =
                    (double)(nganSach - mau.NganSach)
                    / khoangNganSach;

                // One-hot encoding cho nhu cau:
                // Cung nhu cau: khoang cach binh phuong = 0
                // Khac nhu cau: khoang cach binh phuong = 2

                double dNhuCau =
                    mau.NhuCau == nhuCau ? 0 : 2;

                double khoangCach =
                    Math.Sqrt(
                        Math.Pow(dNganSach, 2)
                        + dNhuCau);

                // Lay danh sach linh kien cua cau hinh
                var linhKien = mau.ChiTietCauHinhMau
                    .GroupBy(ct => ct.MaSanPham)
                    .Select(nhom =>
                        new LinhKienBuildViewModel
                        {
                            SanPham = nhom.First().SanPham,

                            SoLuong = nhom.Sum(x =>
                                x.SoLuong)
                        })
                    .ToList();

                // Kiem tra tuong thich
                var ketQua = KiemTra(linhKien);

                if (!ketQua.HopLe)
                {
                    continue;
                }

                // Khong vuot ngan sach thuc te
                if (ketQua.TongTien > nganSach)
                {
                    continue;
                }

                danhSachKetQua.Add(
                    new GoiYCauHinhViewModel
                    {
                        MaCauHinh = mau.MaCauHinh,

                        TenCauHinh = mau.TenCauHinh,

                        NhuCau = mau.NhuCau,

                        NganSachMau = mau.NganSach,

                        KhoangCach = khoangCach,

                        KetQua = ketQua
                    });
            }

            // Sap xep theo khoang cach KNN
            // Va loai bo cau hinh trung linh kien

            return danhSachKetQua
                .OrderBy(x => x.KhoangCach)
                .ThenBy(x => x.TongTien)
                .GroupBy(x =>
                    string.Join("-",
                        x.KetQua.DanhSach
                            .OrderBy(ct =>
                                ct.SanPham.MaSanPham)
                            .Select(ct =>
                                $"{ct.SanPham.MaSanPham}:{ct.SoLuong}")))
                .Select(nhom => nhom.First())
                .Take(k)
                .ToList();
        }
    }
}