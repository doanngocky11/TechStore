using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using TechStore.Data;
using TechStore.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// ================= KET NOI MYSQL =================

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Chưa cấu hình DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    )
);

// ================= BAM MAT KHAU =================

builder.Services.AddScoped<
    IPasswordHasher<TaiKhoan>,
    PasswordHasher<TaiKhoan>>();

// ================= XAC THUC COOKIE =================

builder.Services
    .AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/TaiKhoan/DangNhap";
        options.AccessDeniedPath = "/TaiKhoan/TuChoi";
        options.ReturnUrlParameter = "duongDanTroVe";

        options.Cookie.Name = "TechStore.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;
        // ================= KIEM TRA TAI KHOAN =================

        options.Events.OnValidatePrincipal = async context =>
        {
            var maTaiKhoan = context.Principal?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            bool hopLe = false;

            if (int.TryParse(maTaiKhoan, out int ma))
            {
                var db = context.HttpContext.RequestServices
                    .GetRequiredService<ApplicationDbContext>();

                var taiKhoan = await db.TaiKhoan
                    .AsNoTracking()
                    .Where(x => x.MaTaiKhoan == ma)
                    .Select(x => new
                    {
                        x.HoatDong,
                        x.VaiTro,
                        x.MatKhauBam
                    })
                    .FirstOrDefaultAsync();

                var vaiTroCookie = context.Principal?
                    .FindFirst(ClaimTypes.Role)?.Value;

                var phienMatKhauCookie = context.Principal?
    .FindFirst("PhienMatKhau")?.Value;

                if (taiKhoan != null)
                {
                    var phienMatKhauHienTai =
                        Convert.ToHexString(
                            System.Security.Cryptography.SHA256.HashData(
                                System.Text.Encoding.UTF8.GetBytes(
                                    taiKhoan.MatKhauBam
                                )
                            )
                        );

                    hopLe = taiKhoan.HoatDong
                        && taiKhoan.VaiTro.ToString() == vaiTroCookie
                        && phienMatKhauCookie == phienMatKhauHienTai;
                }
            }

            if (!hopLe)
            {
                context.RejectPrincipal();

                await context.HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme
                );
            }
        };
    });

builder.Services.AddAuthorization();

// ================= KHOI TAO UNG DUNG =================

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// ================= ROUTE ADMIN =================

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=TongQuan}/{action=Index}/{id?}"
);

// ================= ROUTE KHACH HANG =================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=TrangChu}/{action=Index}/{id?}"
);

app.Run();