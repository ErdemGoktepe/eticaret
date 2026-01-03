using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECommerceApp.Data;
using ECommerceApp.Models;

namespace ECommerceApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // Ana sayfa - Tüm ürünleri listele
        public async Task<IActionResult> Index()
        {
            // Ürünleri kategorileriyle birlikte getir
            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(products);
        }

        // Kategori bazlı ürün listeleme
        public async Task<IActionResult> Category(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products.Where(p => p.IsActive))
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            ViewBag.CategoryName = category.Name;
            return View("Index", category.Products.ToList());
        }

        // Ürün detay sayfası
        public async Task<IActionResult> ProductDetail(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // ==================== AJAX ARAMA ====================
        /// <summary>
        /// AJAX ile ürün arama - Sayfa yenilenmeden veritabanından veri çeker
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Search(string q)
        {
            if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
            {
                return Json(new List<object>());
            }

            // Veritabanında arama yap
            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && 
                       (p.Name.Contains(q) || 
                        p.Description!.Contains(q) ||
                        p.Category!.Name.Contains(q)))
                .Take(8) // Maksimum 8 sonuç
                .Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    imageUrl = p.ImageUrl,
                    price = p.Price,
                    priceFormatted = p.Price.ToString("C", new System.Globalization.CultureInfo("tr-TR")),
                    categoryName = p.Category!.Name,
                    stock = p.Stock
                })
                .ToListAsync();

            return Json(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
