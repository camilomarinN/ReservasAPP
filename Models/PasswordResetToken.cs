namespace ReservasApp.Models
{
    public class PasswordResetToken
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        public required string TokenHash { get; set; }

        public DateTime FechaExpiracion { get; set; }

        public bool Usado { get; set; }

        public DateTime FechaCreacion { get; set; }

        public Usuario Usuario { get; set; } = null!;
    }
}