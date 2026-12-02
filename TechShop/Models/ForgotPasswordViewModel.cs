using System.ComponentModel.DataAnnotations;
namespace TechShop.Models
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Введите Email")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
