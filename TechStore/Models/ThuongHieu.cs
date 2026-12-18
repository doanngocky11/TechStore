using System.ComponentModel.DataAnnotations;

namespace TechStore.Models;

public class ThuongHieu
{
    [Key]
    public int MaThuongHieu { get; set; }

    [Required, MaxLength(100)]
    public string TenThuongHieu { get; set; } = "";

    public string? Logo { get; set; }

    public string? MoTa { get; set; }

    public bool HoatDong { get; set; } = true;
}