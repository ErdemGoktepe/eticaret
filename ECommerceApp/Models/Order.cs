using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceApp.Models
{
    public enum OrderStatus
    {
        Pending = 0,      // Beklemede
        Confirmed = 1,    // Onaylandı
        Shipped = 2,      // Kargoya verildi
        Delivered = 3,    // Teslim edildi
        Cancelled = 4     // İptal edildi
    }

    public class Order
    {
        public int Id { get; set; }

        [Display(Name = "Sipariş Numarası")]
        [StringLength(50)]
        public string OrderNumber { get; set; } = string.Empty;

        [Display(Name = "Sipariş Tarihi")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Display(Name = "Toplam Tutar")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Sipariş Durumu")]
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        [Display(Name = "Teslimat Adresi")]
        [StringLength(500)]
        public string? ShippingAddress { get; set; }

        [Display(Name = "Not")]
        [StringLength(1000)]
        public string? Notes { get; set; }

        // Foreign Key - Kullanıcı ilişkisi
        [Required]
        [Display(Name = "Kullanıcı")]
        public int UserId { get; set; }

        // Navigation Property - Siparişi veren kullanıcı
        public virtual User? User { get; set; }

        // Navigation Property - Sipariş kalemleri
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
