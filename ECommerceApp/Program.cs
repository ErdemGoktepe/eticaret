using ECommerceApp.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ========== SERVİS KONFİGÜRASYONLARI ==========

// MVC servislerini ekle
builder.Services.AddControllersWithViews();

// Entity Framework Core - SQLite bağlantısı
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Session konfigürasyonu
builder.Services.AddDistributedMemoryCache(); // Session için bellek önbelleği
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session süresi: 30 dakika
    options.Cookie.HttpOnly = true; // JavaScript erişimini engelle (güvenlik)
    options.Cookie.IsEssential = true; // GDPR uyumluluğu için gerekli
    options.Cookie.Name = ".ECommerceApp.Session"; // Session cookie adı
});

// HttpContext erişimi için (Session kullanımında faydalı)
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// ========== MIDDLEWARE KONFİGÜRASYONLARI ==========

// Geliştirme ortamı için hata sayfası
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Session middleware'i - UseRouting'den sonra, UseAuthorization'dan önce olmalı
app.UseSession();

app.UseAuthorization();

// Varsayılan route tanımı
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
