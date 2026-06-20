using System.ComponentModel.DataAnnotations;

namespace ReservasApp.ViewModels
{
    public class ResetPasswordViewModel
    {
        [Required]
        public string Token { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string NuevaPassword { get; set; } = string.Empty;

        [Required]
        [Compare("NuevaPassword")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }
}