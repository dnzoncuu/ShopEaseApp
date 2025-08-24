using System.ComponentModel.DataAnnotations;

namespace ShopEaseApp.WebApi.Models
{
    public class OrderUpdateRequest
    {
        [Required(ErrorMessage = "Ürün listesi boş olamaz.")]
        [MinLength(1, ErrorMessage = "En az bir ürün seçmelisiniz.")]
        public List<OrderProductRequest> Products { get; set; }
    }
}
