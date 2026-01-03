using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ECommerceApp.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedProductsWithUnsplash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Password = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Address = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Role = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Stock = table.Column<int>(type: "INTEGER", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderNumber = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    OrderDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    ShippingAddress = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Elektronik ürünler ve aksesuarlar", "Elektronik" },
                    { 2, "Erkek, kadın ve çocuk giyim ürünleri", "Giyim" },
                    { 3, "Ev dekorasyonu ve yaşam ürünleri", "Ev & Yaşam" },
                    { 4, "Spor ekipmanları ve outdoor ürünleri", "Spor & Outdoor" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Address", "CreatedAt", "Email", "FullName", "IsActive", "Password", "Phone", "Role" },
                values: new object[,]
                {
                    { 1, "İstanbul, Türkiye", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@eticaret.com", "Admin Kullanıcı", true, "admin123", "0555 555 5555", 1 },
                    { 2, "Ankara, Türkiye", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "musteri@eticaret.com", "Test Müşteri", true, "musteri123", "0544 444 4444", 0 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "ImageUrl", "IsActive", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Apple iPhone 15 Pro Max, 256GB, Titanium Blue, A17 Pro çip, 48MP kamera sistemi", "https://images.unsplash.com/photo-1592750475338-74b7b21085ab?w=500&q=80", true, "iPhone 15 Pro Max", 74999.99m, 50 },
                    { 2, 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Apple MacBook Pro 16 inç, M3 Pro çip, 18GB RAM, 512GB SSD, Space Gray", "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=500&q=80", true, "MacBook Pro 16", 89999.99m, 25 },
                    { 3, 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sony kablosuz kulaklık, aktif gürültü engelleme, 30 saat pil ömrü", "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=500&q=80", true, "Sony WH-1000XM5", 8999.99m, 75 },
                    { 4, 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Apple iPad Air 10.9 inç, M1 çip, 256GB, Wi-Fi, Starlight", "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=500&q=80", true, "iPad Air 5", 24999.99m, 35 },
                    { 5, 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Slim fit erkek blazer ceket, %100 yün, lacivert", "https://images.unsplash.com/photo-1594938298603-c8148c4dae35?w=500&q=80", true, "Premium Erkek Blazer", 2499.99m, 40 },
                    { 6, 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hakiki deri kadın motor ceketi, siyah, fermuarlı", "https://images.unsplash.com/photo-1551028719-00167b16eac5?w=500&q=80", true, "Kadın Deri Ceket", 4999.99m, 30 },
                    { 7, 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Unisex oversize kapüşonlu sweatshirt, pamuklu, krem rengi", "https://images.unsplash.com/photo-1556821840-3a63f95609a7?w=500&q=80", true, "Oversize Hoodie", 699.99m, 120 },
                    { 8, 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Erkek slim fit kot pantolon, streç denim, mavi", "https://images.unsplash.com/photo-1542272604-787c3835535d?w=500&q=80", true, "Slim Fit Jean", 899.99m, 85 },
                    { 9, 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "LED masa lambası, dokunmatik kontrol, 3 renk modu, şarj edilebilir", "https://images.unsplash.com/photo-1507473885765-e6ed057f782c?w=500&q=80", true, "Minimalist Masa Lambası", 599.99m, 60 },
                    { 10, 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "El yapımı seramik vazo seti, 3 parça, beyaz mat", "https://images.unsplash.com/photo-1612198188060-c7c2a3b66eae?w=500&q=80", true, "Seramik Vazo Seti", 449.99m, 45 },
                    { 11, 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Otomatik espresso makinesi, süt köpürtücülü, 15 bar basınç", "https://images.unsplash.com/photo-1517668808822-9ebb02f2a0e6?w=500&q=80", true, "Kahve Makinesi", 7999.99m, 20 },
                    { 12, 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "King size pamuklu nevresim takımı, 4 parça, antrasit gri", "https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?w=500&q=80", true, "Pamuklu Nevresim Takımı", 1299.99m, 55 },
                    { 13, 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nike Air Max 270 koşu ayakkabısı, siyah/beyaz, Air yastıklama", "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=500&q=80", true, "Nike Air Max 270", 3999.99m, 65 },
                    { 14, 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Profesyonel yoga matı, 6mm kalınlık, kaymaz yüzey, taşıma askılı", "https://images.unsplash.com/photo-1601925260368-ae2f83cf8b7f?w=500&q=80", true, "Yoga Matı Premium", 499.99m, 90 },
                    { 15, 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "40L kapasiteli dağcı çantası, su geçirmez, ergonomik tasarım", "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=500&q=80", true, "Dağcı Sırt Çantası", 1899.99m, 35 },
                    { 16, 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "GPS, kalp atış hızı ölçer, 50m su geçirmez, 14 gün pil ömrü", "https://images.unsplash.com/photo-1579586337278-3befd40fd17a?w=500&q=80", true, "Akıllı Fitness Saati", 2999.99m, 45 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderNumber",
                table: "Orders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
