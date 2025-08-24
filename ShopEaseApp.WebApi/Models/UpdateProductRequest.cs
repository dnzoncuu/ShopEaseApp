using System.ComponentModel.DataAnnotations;

namespace ShopEaseApp.WebApi.Models
{
    public class UpdateProductRequest
    {
        [Required(ErrorMessage = "Ürün Adı zorunludur")]
        public string ProductName { get; set; }
        [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalı")]
        public decimal Price { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Stok adedi negatif olamaz")]
        public int StockQuantity { get; set; }
    }
}
