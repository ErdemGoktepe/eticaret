using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECommerceApp.Data;
using ECommerceApp.Models;
using ECommerceApp.Models.ViewModels;
using ECommerceApp.Helpers;

namespace ECommerceApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==================== GİRİŞ (LOGIN) ====================
        
        /// <summary>
        /// Giriş sayfasını göster
        /// </summary>
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            // Zaten giriş yapmışsa ana sayfaya yönlendir
            if (HttpContext.Session.GetInt32(SessionKeys.UserId) != null)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        /// <summary>
        /// Giriş işlemini gerçekleştir
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Kullanıcıyı veritabanında ara
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email && u.IsActive);

            if (user == null)
            {
                ModelState.AddModelError("", "Bu e-posta adresiyle kayıtlı kullanıcı bulunamadı.");
                return View(model);
            }

            // Şifre kontrolü (gerçek projede hash karşılaştırması yapılmalı)
            if (user.Password != model.Password)
            {
                ModelState.AddModelError("", "Şifre hatalı.");
                return View(model);
            }

            // ========== SESSION'A KULLANICI BİLGİLERİNİ KAYDET ==========
            HttpContext.Session.SetInt32(SessionKeys.UserId, user.Id);
            HttpContext.Session.SetString(SessionKeys.UserName, user.FullName);
            HttpContext.Session.SetString(SessionKeys.UserEmail, user.Email);
            HttpContext.Session.SetString(SessionKeys.UserRole, user.Role.ToString());

            TempData["SuccessMessage"] = $"Hoş geldiniz, {user.FullName}!";

            // ReturnUrl varsa oraya, yoksa ana sayfaya yönlendir
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        // ==================== ÇIKIŞ (LOGOUT) ====================
        
        /// <summary>
        /// Çıkış işlemini gerçekleştir
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            // Session'ı temizle
            HttpContext.Session.Clear();

            TempData["SuccessMessage"] = "Başarıyla çıkış yaptınız.";
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// GET ile çıkış (link ile)
        /// </summary>
        [HttpGet]
        public IActionResult LogoutConfirm()
        {
            return View();
        }

        // ==================== KAYIT (REGISTER) ====================
        
        /// <summary>
        /// Kayıt sayfasını göster
        /// </summary>
        [HttpGet]
        public IActionResult Register()
        {
            // Zaten giriş yapmışsa ana sayfaya yönlendir
            if (HttpContext.Session.GetInt32(SessionKeys.UserId) != null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        /// <summary>
        /// Kayıt işlemini gerçekleştir
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // E-posta zaten kayıtlı mı kontrol et
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "Bu e-posta adresi zaten kullanılıyor.");
                return View(model);
            }

            // Yeni kullanıcı oluştur
            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                Password = model.Password, // Gerçek projede hash'lenmeli!
                Phone = model.Phone,
                Address = model.Address,
                Role = UserRole.Customer,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Otomatik giriş yap
            HttpContext.Session.SetInt32(SessionKeys.UserId, user.Id);
            HttpContext.Session.SetString(SessionKeys.UserName, user.FullName);
            HttpContext.Session.SetString(SessionKeys.UserEmail, user.Email);
            HttpContext.Session.SetString(SessionKeys.UserRole, user.Role.ToString());

            TempData["SuccessMessage"] = "Kayıt başarılı! Hoş geldiniz, " + user.FullName;
            return RedirectToAction("Index", "Home");
        }

        // ==================== KULLANICI PROFİLİ ====================
        
        /// <summary>
        /// Profil sayfası
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = HttpContext.Session.GetInt32(SessionKeys.UserId);
            
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            var user = await _context.Users.FindAsync(userId);
            
            if (user == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }

            return View(user);
        }

        // ==================== SİPARİŞLERİM ====================
        
        /// <summary>
        /// Kullanıcının siparişlerini listele
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Orders()
        {
            var userId = HttpContext.Session.GetInt32(SessionKeys.UserId);
            
            if (userId == null)
            {
                return RedirectToAction("Login", new { returnUrl = "/Account/Orders" });
            }

            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // ==================== AJAX: SESSION KONTROLÜ ====================
        
        /// <summary>
        /// AJAX ile session durumunu kontrol et
        /// </summary>
        [HttpGet]
        public IActionResult CheckSession()
        {
            var userId = HttpContext.Session.GetInt32(SessionKeys.UserId);
            
            if (userId == null)
            {
                return Json(new { isLoggedIn = false });
            }

            return Json(new
            {
                isLoggedIn = true,
                userName = HttpContext.Session.GetString(SessionKeys.UserName),
                userEmail = HttpContext.Session.GetString(SessionKeys.UserEmail),
                userRole = HttpContext.Session.GetString(SessionKeys.UserRole)
            });
        }
    }
}
