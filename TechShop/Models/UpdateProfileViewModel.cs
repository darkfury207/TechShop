using System.ComponentModel.DataAnnotations;

namespace TechShop.Models
{
    public class UpdateProfileViewModel
    {
        [Required(ErrorMessage = "Введите имя")]
        [Display(Name = "Имя и Фамилия")]
        public string FullName { get; set; } = string.Empty;

        [RegularExpression(@"^\+?[0-9\s\-\(\)]{10,20}$", ErrorMessage = "Введите корректный номер телефона (например, +7 (777) 123-45-67)")]
        [Display(Name = "Номер телефона")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Адрес доставки")]
        public string? Address { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Неверный формат Email")]
        public string Email { get; set; } = string.Empty;
    }
}