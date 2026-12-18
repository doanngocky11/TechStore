using System.ComponentModel.DataAnnotations;

namespace TechStore.Models;

public class DanhMuc
{
    [Key]
    public int MaDanhMuc { get; set; }

    [Required, MaxLength(100)]
    public string TenDanhMuc { get; set; } = "";

    public LoaiLinhKien Loai { get; set; }

    public string? MoTa { get; set; }

    public bool HoatDong { get; set; } = true;
}