using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechStore.Models;

public class CauHinhMau
{
    [Key]
    public int MaCauHinh { get; set; }

    [Required, MaxLength(200)]
    public string TenCauHinh { get; set; } = "";

    public NhuCauSuDung NhuCau { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal NganSach { get; set; }

    public string? MoTa { get; set; }

    public bool HoatDong { get; set; } = true;

    public ICollection<ChiTietCauHinhMau> ChiTietCauHinhMau { get; set; }
        = new List<ChiTietCauHinhMau>();
}