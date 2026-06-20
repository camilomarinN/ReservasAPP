using System.ComponentModel.DataAnnotations;

namespace ReservasApp.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Correo { get; set; } = string.Empty;
    }
}