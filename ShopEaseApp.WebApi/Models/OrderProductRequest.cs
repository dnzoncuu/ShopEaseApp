using System.ComponentModel.DataAnnotations;

namespace ShopEaseApp.WebApi.Models
{
    public class OrderProductRequest
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Miktar 1’den küçük olamaz.")]
        public int Quantity { get; set; }
    }
}
