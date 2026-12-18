using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace TechStore.ViewModels
{
    public class HoSoViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
        [StringLength(100,
            ErrorMessage = "Họ tên không vượt quá 100 ký tự.")]
        public string HoTen { get; set; } = "";

        [BindNever]
        public string Email { get; set; } = "";

        [RegularExpression(
            @"^0[0-9]{9}$",
            ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string? SoDienThoai { get; set; }

        [StringLength(200,
            ErrorMessage = "Địa chỉ không vượt quá 200 ký tự.")]
        public string? DiaChi { get; set; }

        [BindNever]
        public DateTime NgayTao { get; set; }
    }
}