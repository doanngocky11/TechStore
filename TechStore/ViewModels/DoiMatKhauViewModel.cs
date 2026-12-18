using System.ComponentModel.DataAnnotations;

namespace TechStore.ViewModels
{
    public class DoiMatKhauViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại.")]
        [DataType(DataType.Password)]
        public string MatKhauHienTai { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới.")]
        [StringLength(100,
            MinimumLength = 8,
            ErrorMessage = "Mật khẩu phải từ 8 đến 100 ký tự.")]
        [DataType(DataType.Password)]
        public string MatKhauMoi { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu mới.")]
        [Compare(nameof(MatKhauMoi),
            ErrorMessage = "Mật khẩu xác nhận không khớp.")]
        [DataType(DataType.Password)]
        public string XacNhanMatKhau { get; set; } = "";
    }
}