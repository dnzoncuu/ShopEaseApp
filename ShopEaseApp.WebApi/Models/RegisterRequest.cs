using System.ComponentModel.DataAnnotations;

namespace ShopEaseApp.WebApi.Models
{
    public class RegisterRequest
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [RegularExpression(@"^(?:\+90|0)?[1-9]\d{9}$", ErrorMessage = "Geçerli bir Türkiye telefon numarası giriniz.")]
        public string PhoneNumber { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
