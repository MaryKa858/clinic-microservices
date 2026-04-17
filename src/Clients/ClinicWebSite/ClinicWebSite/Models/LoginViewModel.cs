using System.ComponentModel.DataAnnotations;

namespace ClinicWebSite.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Введите телефон")]
        [Display(Name = "Номер телефона")]
        [Phone(ErrorMessage = "Введите корректный номер телефона")]
        public string Phone { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}