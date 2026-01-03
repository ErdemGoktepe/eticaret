using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECommerceApp.Data;
using ECommerceApp.Models;
using ECommerceApp.Models.ViewModels;
using ECommerceApp.Helpers;

namespace ECommerceApp.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==================== SEPET SAYFASI ====================
        
        /// <summary>
        /// Sepet sayfasını göster
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            var cart = GetCartFromSession();
            return View(cart);
        }

        // ==================== SEPETE EKLE (AJAX) ====================
        
        /// <summary>
        /// AJAX ile sepete ürün ekle
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            try
            {
                // Ürünü veritabanından getir
                var product = await _context.Products.FindAsync(productId);
                
                if (product == null)
                {
                    return Json(new { success = false, message = "Ürün bulunamadı." });
                }

                if (!product.IsActive)
                {
                    return Json(new { success = false, message = "Bu ürün şu anda satışta değil." });
                }

                if (product.Stock < quantity)
                {
                    return Json(new { success = false, message = "Yeterli stok bulunmamaktadır." });
                }

                // Session'dan sepeti al
                var cart = GetCartFromSession();

                // Ürün zaten sepette var mı?
                var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);

                if (existingItem != null)
                {
                    // Miktarı artır
                    if (existingItem.Quantity + quantity > product.Stock)
                    {
                        return Json(new { success = false, message = "Stok miktarı aşıldı." });
                    }
                    existingItem.Quantity += quantity;
                }
                else
                {
                    // Yeni ürün ekle
                    cart.Items.Add(new CartItemViewModel
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        ImageUrl = product.ImageUrl,
                        Price = product.Price,
                        Quantity = quantity
                    });
                }

                // Session'a kaydet
                SaveCartToSession(cart);

                return Json(new
                {
                    success = true,
                    message = "Ürün sepete eklendi!",
                    cartCount = cart.TotalItems,
                    cartTotal = cart.Total.ToString("C", new System.Globalization.CultureInfo("tr-TR"))
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
            }
        }

        // ==================== SEPETTEN KALDIR (AJAX) ====================
        
        /// <summary>
        /// AJAX ile sepetten ürün kaldır
        /// </summary>
        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            try
            {
                var cart = GetCartFromSession();
                var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);

                if (item != null)
                {
                    cart.Items.Remove(item);
                    SaveCartToSession(cart);
                }

                return Json(new
                {
                    success = true,
                    message = "Ürün sepetten kaldırıldı.",
                    cartCount = cart.TotalItems,
                    cartTotal = cart.Total.ToString("C", new System.Globalization.CultureInfo("tr-TR")),
                    subTotal = cart.SubTotal.ToString("C", new System.Globalization.CultureInfo("tr-TR")),
                    shippingCost = cart.ShippingCost.ToString("C", new System.Globalization.CultureInfo("tr-TR"))
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
            }
        }

        // ==================== MİKTAR GÜNCELLE (AJAX) ====================
        
        /// <summary>
        /// AJAX ile sepetteki ürün miktarını güncelle
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
        {
            try
            {
                if (quantity < 1)
                {
                    return await Task.FromResult(RemoveFromCart(productId));
                }

                var product = await _context.Products.FindAsync(productId);
                
                if (product == null)
                {
                    return Json(new { success = false, message = "Ürün bulunamadı." });
                }

                if (quantity > product.Stock)
                {
                    return Json(new { success = false, message = $"Maksimum {product.Stock} adet ekleyebilirsiniz." });
                }

                var cart = GetCartFromSession();
                var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);

                if (item != null)
                {
                    item.Quantity = quantity;
                    SaveCartToSession(cart);
                }

                return Json(new
                {
                    success = true,
                    message = "Miktar güncellendi.",
                    cartCount = cart.TotalItems,
                    cartTotal = cart.Total.ToString("C", new System.Globalization.CultureInfo("tr-TR")),
                    subTotal = cart.SubTotal.ToString("C", new System.Globalization.CultureInfo("tr-TR")),
                    shippingCost = cart.ShippingCost.ToString("C", new System.Globalization.CultureInfo("tr-TR")),
                    itemTotal = item?.TotalPrice.ToString("C", new System.Globalization.CultureInfo("tr-TR"))
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
            }
        }

        // ==================== SEPET SAYISI (AJAX) ====================
        
        /// <summary>
        /// AJAX ile sepet sayısını getir
        /// </summary>
        [HttpGet]
        public IActionResult GetCartCount()
        {
            var cart = GetCartFromSession();
            return Json(new
            {
                count = cart.TotalItems,
                total = cart.Total.ToString("C", new System.Globalization.CultureInfo("tr-TR"))
            });
        }

        // ==================== SEPETİ TEMİZLE ====================
        
        /// <summary>
        /// Sepeti tamamen temizle
        /// </summary>
        [HttpPost]
        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove(SessionKeys.Cart);
            
            return Json(new
            {
                success = true,
                message = "Sepet temizlendi.",
                cartCount = 0
            });
        }

        // ==================== SİPARİŞ VER ====================
        
        /// <summary>
        /// Sipariş oluştur
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(string? shippingAddress, string? notes)
        {
            // Kullanıcı kontrolü
            var userId = HttpContext.Session.GetInt32(SessionKeys.UserId);
            
            if (userId == null)
            {
                TempData["ErrorMessage"] = "Sipariş vermek için giriş yapmalısınız.";
                return RedirectToAction("Login", "Account", new { returnUrl = "/Cart" });
            }

            var cart = GetCartFromSession();

            if (!cart.Items.Any())
            {
                TempData["ErrorMessage"] = "Sepetiniz boş.";
                return RedirectToAction("Index");
            }

            try
            {
                // Sipariş oluştur
                var order = new Order
                {
                    OrderNumber = "ORD-" + DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + userId,
                    OrderDate = DateTime.Now,
                    UserId = userId.Value,
                    TotalAmount = cart.Total,
                    Status = OrderStatus.Pending,
                    ShippingAddress = shippingAddress,
                    Notes = notes
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Sipariş kalemlerini ekle
                foreach (var item in cart.Items)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.Price
                    };

                    _context.OrderItems.Add(orderItem);

                    // Stok güncelle
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product != null)
                    {
                        product.Stock -= item.Quantity;
                    }
                }

                await _context.SaveChangesAsync();

                // Sepeti temizle
                HttpContext.Session.Remove(SessionKeys.Cart);

                TempData["SuccessMessage"] = $"Siparişiniz başarıyla oluşturuldu! Sipariş No: {order.OrderNumber}";
                return RedirectToAction("Orders", "Account");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Sipariş oluşturulurken bir hata oluştu: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ==================== YARDIMCI METODLAR ====================
        
        /// <summary>
        /// Session'dan sepeti al
        /// </summary>
        private CartViewModel GetCartFromSession()
        {
            return HttpContext.Session.GetObject<CartViewModel>(SessionKeys.Cart) 
                   ?? new CartViewModel();
        }

        /// <summary>
        /// Sepeti Session'a kaydet
        /// </summary>
        private void SaveCartToSession(CartViewModel cart)
        {
            HttpContext.Session.SetObject(SessionKeys.Cart, cart);
        }
    }
}
