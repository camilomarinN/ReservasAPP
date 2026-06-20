namespace ReservasApp.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        public required string Nombres { get; set; }

        public required string Apellidos { get; set; }

        public required string Documento { get; set; }

        public required string Correo { get; set; }

        public string? Telefono { get; set; }

        public required string PasswordHash { get; set; }

        public DateTime FechaRegistro { get; set; }

        public bool Activo { get; set; }

         public int RolId { get; set; }

         public Rol Rol { get; set; } = null!;
        public ICollection<Reserva> Reservas { get; set; }
            = new List<Reserva>();

        public ICollection<PasswordResetToken> PasswordResetTokens { get; set; }
            = new List<PasswordResetToken>();
    }
}