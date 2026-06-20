namespace ReservasApp.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        public int EstadoReservaId { get; set; }

        public DateTime FechaReserva { get; set; }

        public DateTime FechaIngreso { get; set; }

        public DateTime FechaSalida { get; set; }

        public int CantidadPersonas { get; set; }

        public int CantidadHabitaciones { get; set; }

        public bool IncluyeLavanderia { get; set; }

        public decimal Total { get; set; }

        public string? Observaciones { get; set; }

        public Usuario Usuario { get; set; } = null!;

        public EstadoReserva EstadoReserva { get; set; } = null!;

        public ICollection<ReservaAlojamiento> ReservaAlojamientos { get; set; }
            = new List<ReservaAlojamiento>();

        public ICollection<Pago> Pagos { get; set; }
            = new List<Pago>();
    }
}
