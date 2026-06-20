using System.ComponentModel.DataAnnotations;

namespace ReservasApp.Models.ViewModels.Usuarios
{
    public class EditarUsuarioViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Nombres { get; set; } = string.Empty;

        [Required]
        public string Apellidos { get; set; } = string.Empty;

        [Required]
        public string Documento { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Correo { get; set; } = string.Empty;

        public string? Telefono { get; set; }

        public bool Activo { get; set; }
    }
}