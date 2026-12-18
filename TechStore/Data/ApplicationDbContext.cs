using Microsoft.EntityFrameworkCore;
using TechStore.Models;

namespace TechStore.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<TaiKhoan> TaiKhoan => Set<TaiKhoan>();
    public DbSet<DanhMuc> DanhMuc => Set<DanhMuc>();
    public DbSet<ThuongHieu> ThuongHieu => Set<ThuongHieu>();
    public DbSet<SanPham> SanPham => Set<SanPham>();

    public DbSet<ThongSoKyThuat> ThongSoKyThuat
        => Set<ThongSoKyThuat>();

    public DbSet<GioHang> GioHang => Set<GioHang>();

    public DbSet<ChiTietGioHang> ChiTietGioHang
        => Set<ChiTietGioHang>();

    public DbSet<DonHang> DonHang => Set<DonHang>();

    public DbSet<ChiTietDonHang> ChiTietDonHang
        => Set<ChiTietDonHang>();

    public DbSet<CauHinhMau> CauHinhMau
        => Set<CauHinhMau>();

    public DbSet<ChiTietCauHinhMau> ChiTietCauHinhMau
        => Set<ChiTietCauHinhMau>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Kiem tra xung dot khi cap nhat ton kho

        modelBuilder.Entity<SanPham>()
            .Property(x => x.SoLuong)
            .IsConcurrencyToken();

        // Đặt tên bảng tiếng Việt không dấu
        modelBuilder.Entity<TaiKhoan>().ToTable("TaiKhoan");
        modelBuilder.Entity<DanhMuc>().ToTable("DanhMuc");
        modelBuilder.Entity<ThuongHieu>().ToTable("ThuongHieu");
        modelBuilder.Entity<SanPham>().ToTable("SanPham");

        modelBuilder.Entity<ThongSoKyThuat>()
            .ToTable("ThongSoKyThuat");

        modelBuilder.Entity<GioHang>().ToTable("GioHang");

        modelBuilder.Entity<ChiTietGioHang>()
            .ToTable("ChiTietGioHang");

        modelBuilder.Entity<DonHang>().ToTable("DonHang");

        modelBuilder.Entity<ChiTietDonHang>()
            .ToTable("ChiTietDonHang");

        modelBuilder.Entity<CauHinhMau>()
            .ToTable("CauHinhMau");

        modelBuilder.Entity<ChiTietCauHinhMau>()
            .ToTable("ChiTietCauHinhMau");

        // Email không được trùng
        modelBuilder.Entity<TaiKhoan>()
            .HasIndex(x => x.Email)
            .IsUnique();

        // Mỗi tài khoản có một giỏ hàng
        modelBuilder.Entity<GioHang>()
            .HasIndex(x => x.MaTaiKhoan)
            .IsUnique();

        // Không trùng sản phẩm trong một giỏ hàng
        modelBuilder.Entity<ChiTietGioHang>()
            .HasIndex(x => new
            {
                x.MaGioHang,
                x.MaSanPham
            })
            .IsUnique();

        // Sản phẩm - Thông số kỹ thuật (1-1)
        modelBuilder.Entity<SanPham>()
            .HasOne(x => x.ThongSoKyThuat)
            .WithOne(x => x.SanPham)
            .HasForeignKey<ThongSoKyThuat>(x => x.MaSanPham);

        // Không xóa sản phẩm đã có trong đơn hàng
        modelBuilder.Entity<ChiTietDonHang>()
            .HasOne(x => x.SanPham)
            .WithMany()
            .HasForeignKey(x => x.MaSanPham)
            .OnDelete(DeleteBehavior.Restrict);

        // Không xóa tài khoản đã có đơn hàng
        modelBuilder.Entity<DonHang>()
            .HasOne(x => x.TaiKhoan)
            .WithMany()
            .HasForeignKey(x => x.MaTaiKhoan)
            .OnDelete(DeleteBehavior.Restrict);

        // Không xóa danh mục đang có sản phẩm
        modelBuilder.Entity<SanPham>()
            .HasOne(x => x.DanhMuc)
            .WithMany()
            .HasForeignKey(x => x.MaDanhMuc)
            .OnDelete(DeleteBehavior.Restrict);

        // Không xóa thương hiệu đang có sản phẩm
        modelBuilder.Entity<SanPham>()
            .HasOne(x => x.ThuongHieu)
            .WithMany()
            .HasForeignKey(x => x.MaThuongHieu)
            .OnDelete(DeleteBehavior.Restrict);

        // Không trùng linh kiện trong cấu hình mẫu
        modelBuilder.Entity<ChiTietCauHinhMau>()
            .HasIndex(x => new
            {
                x.MaCauHinh,
                x.MaSanPham
            })
            .IsUnique();

        modelBuilder.Entity<ChiTietCauHinhMau>()
            .HasOne(x => x.SanPham)
            .WithMany()
            .HasForeignKey(x => x.MaSanPham)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ChiTietGioHang>()
            .HasOne(x => x.SanPham)
            .WithMany()
            .HasForeignKey(x => x.MaSanPham)
            .OnDelete(DeleteBehavior.Restrict);
    }
}