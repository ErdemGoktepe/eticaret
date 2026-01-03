using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceApp.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Miktar en az 1 olmalıdır.")]
        [Display(Name = "Miktar")]
        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Birim Fiyat")]
        public decimal UnitPrice { get; set; }

        // Hesaplanan alan - Toplam tutar
        [NotMapped]
        [Display(Name = "Toplam")]
        public decimal TotalPrice => Quantity * UnitPrice;

        // Foreign Key - Sipariş ilişkisi
        [Required]
        public int OrderId { get; set; }

        // Navigation Property - Ait olduğu sipariş
        public virtual Order? Order { get; set; }

        // Foreign Key - Ürün ilişkisi
        [Required]
        public int ProductId { get; set; }

        // Navigation Property - Sipariş edilen ürün
        public virtual Product? Product { get; set; }
    }
}
