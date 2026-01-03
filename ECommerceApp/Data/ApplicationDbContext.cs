using Microsoft.EntityFrameworkCore;
using ECommerceApp.Models;

namespace ECommerceApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }

        // DbSet Tanımları - Veritabanı tabloları
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==================== İLİŞKİ KONFİGÜRASYONLARI ====================

            // Category - Product ilişkisi (1-N)
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict); // Kategorisi olan ürün silinemesin

            // User - Order ilişkisi (1-N)
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Order - OrderItem ilişkisi (1-N)
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade); // Sipariş silinirse kalemleri de silinsin

            // Product - OrderItem ilişkisi (1-N)
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // ==================== INDEX TANIMLARI ====================

            // Email unique olmalı
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Sipariş numarası unique olmalı
            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            // ==================== SEED DATA ====================

            // Örnek Kategoriler
            modelBuilder.Entity<Category>().HasData(
                new Category 
                { 
                    Id = 1, 
                    Name = "Elektronik", 
                    Description = "Elektronik ürünler ve aksesuarlar" 
                },
                new Category 
                { 
                    Id = 2, 
                    Name = "Giyim", 
                    Description = "Erkek, kadın ve çocuk giyim ürünleri" 
                },
                new Category 
                { 
                    Id = 3, 
                    Name = "Ev & Yaşam", 
                    Description = "Ev dekorasyonu ve yaşam ürünleri" 
                },
                new Category 
                { 
                    Id = 4, 
                    Name = "Spor & Outdoor", 
                    Description = "Spor ekipmanları ve outdoor ürünleri" 
                }
            );

            // Örnek Ürünler - Unsplash Stok Görselleri ile
            modelBuilder.Entity<Product>().HasData(
                // ===== ELEKTRONİK KATEGORİSİ =====
                new Product 
                { 
                    Id = 1, 
                    Name = "iPhone 15 Pro Max", 
                    Description = "Apple iPhone 15 Pro Max, 256GB, Titanium Blue, A17 Pro çip, 48MP kamera sistemi", 
                    Price = 74999.99m, 
                    Stock = 50, 
                    CategoryId = 1,
                    ImageUrl = "https://images.unsplash.com/photo-1592750475338-74b7b21085ab?w=500&q=80",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Product 
                { 
                    Id = 2, 
                    Name = "MacBook Pro 16", 
                    Description = "Apple MacBook Pro 16 inç, M3 Pro çip, 18GB RAM, 512GB SSD, Space Gray", 
                    Price = 89999.99m, 
                    Stock = 25, 
                    CategoryId = 1,
                    ImageUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=500&q=80",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Product 
                { 
                    Id = 3, 
                    Name = "Sony WH-1000XM5", 
                    Description = "Sony kablosuz kulaklık, aktif gürültü engelleme, 30 saat pil ömrü", 
                    Price = 8999.99m, 
                    Stock = 75, 
                    CategoryId = 1,
                    ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=500&q=80",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Product 
                { 
                    Id = 4, 
                    Name = "iPad Air 5", 
                    Description = "Apple iPad Air 10.9 inç, M1 çip, 256GB, Wi-Fi, Starlight", 
                    Price = 24999.99m, 
                    Stock = 35, 
                    CategoryId = 1,
                    ImageUrl = "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=500&q=80",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                // ===== GİYİM KATEGORİSİ =====
                new Product 
                { 
                    Id = 5, 
                    Name = "Premium Erkek Blazer", 
                    Description = "Slim fit erkek blazer ceket, %100 yün, lacivert", 
                    Price = 2499.99m, 
                    Stock = 40, 
                    CategoryId = 2,
                    ImageUrl = "https://images.unsplash.com/photo-1594938298603-c8148c4dae35?w=500&q=80",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Product 
                { 
                    Id = 6, 
                    Name = "Kadın Deri Ceket", 
                    Description = "Hakiki deri kadın motor ceketi, siyah, fermuarlı", 
                    Price = 4999.99m, 
                    Stock = 30, 
                    CategoryId = 2,
                    ImageUrl = "https://images.unsplash.com/photo-1551028719-00167b16eac5?w=500&q=80",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Product 
                { 
                    Id = 7, 
                    Name = "Oversize Hoodie", 
                    Description = "Unisex oversize kapüşonlu sweatshirt, pamuklu, krem rengi", 
                    Price = 699.99m, 
                    Stock = 120, 
                    CategoryId = 2,
                    ImageUrl = "https://images.unsplash.com/photo-1556821840-3a63f95609a7?w=500&q=80",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Product 
                { 
                    Id = 8, 
                    Name = "Slim Fit Jean", 
                    Description = "Erkek slim fit kot pantolon, streç denim, mavi", 
                    Price = 899.99m, 
                    Stock = 85, 
                    CategoryId = 2,
                    ImageUrl = "https://images.unsplash.com/photo-1542272604-787c3835535d?w=500&q=80",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                // ===== EV & YAŞAM KATEGORİSİ =====
                new Product 
                { 
                    Id = 9, 
                    Name = "Minimalist Masa Lambası", 
                    Description = "LED masa lambası, dokunmatik kontrol, 3 renk modu, şarj edilebilir", 
                    Price = 599.99m, 
                    Stock = 60, 
                    CategoryId = 3,
                    ImageUrl = "https://images.unsplash.com/photo-1507473885765-e6ed057f782c?w=500&q=80",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Product 
                { 
                    Id = 10, 
                    Name = "Seramik Vazo Seti", 
                    Description = "El yapımı seramik vazo seti, 3 parça, beyaz mat", 
                    Price = 449.99m, 
                    Stock = 45, 
                    CategoryId = 3,
                    ImageUrl = "https://images.unsplash.com/photo-1612198188060-c7c2a3b66eae?w=500&q=80",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Product 
                { 
                    Id = 11, 
                    Name = "Kahve Makinesi", 
                    Description = "Otomatik espresso makinesi, süt köpürtücülü, 15 bar basınç", 
                    Price = 7999.99m, 
                    Stock = 20, 
                    CategoryId = 3,
                    ImageUrl = "https://images.unsplash.com/photo-1517668808822-9ebb02f2a0e6?w=500&q=80",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Product 
                { 
                    Id = 12, 
                    Name = "Pamuklu Nevresim Takımı", 
                    Description = "King size pamuklu nevresim takımı, 4 parça, antrasit gri", 
                    Price = 1299.99m, 
                    Stock = 55, 
                    CategoryId = 3,
                    ImageUrl = "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?w=500&q=80",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                // ===== SPOR & OUTDOOR KATEGORİSİ =====
                new Product 
                { 
                    Id = 13, 
                    Name = "Nike Air Max 270", 
                    Description = "Nike Air Max 270 koşu ayakkabısı, siyah/beyaz, Air yastıklama", 
                    Price = 3999.99m, 
                    Stock = 65, 
                    CategoryId = 4,
                    ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=500&q=80",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Product 
                { 
                    Id = 14, 
                    Name = "Yoga Matı Premium", 
                    Description = "Profesyonel yoga matı, 6mm kalınlık, kaymaz yüzey, taşıma askılı", 
                    Price = 499.99m, 
                    Stock = 90, 
                    CategoryId = 4,
                    ImageUrl = "https://images.unsplash.com/photo-1601925260368-ae2f83cf8b7f?w=500&q=80",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Product 
                { 
                    Id = 15, 
                    Name = "Dağcı Sırt Çantası", 
                    Description = "40L kapasiteli dağcı çantası, su geçirmez, ergonomik tasarım", 
                    Price = 1899.99m, 
                    Stock = 35, 
                    CategoryId = 4,
                    ImageUrl = "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=500&q=80",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Product 
                { 
                    Id = 16, 
                    Name = "Akıllı Fitness Saati", 
                    Description = "GPS, kalp atış hızı ölçer, 50m su geçirmez, 14 gün pil ömrü", 
                    Price = 2999.99m, 
                    Stock = 45, 
                    CategoryId = 4,
                    ImageUrl = "https://images.unsplash.com/photo-1579586337278-3befd40fd17a?w=500&q=80",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                }
            );

            // Örnek Admin Kullanıcısı
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FullName = "Admin Kullanıcı",
                    Email = "admin@eticaret.com",
                    Password = "admin123", // Gerçek projede hash'lenmiş olmalı!
                    Role = UserRole.Admin,
                    Phone = "0555 555 5555",
                    Address = "İstanbul, Türkiye",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new User
                {
                    Id = 2,
                    FullName = "Test Müşteri",
                    Email = "musteri@eticaret.com",
                    Password = "musteri123", // Gerçek projede hash'lenmiş olmalı!
                    Role = UserRole.Customer,
                    Phone = "0544 444 4444",
                    Address = "Ankara, Türkiye",
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                }
            );
        }
    }
}
