namespace ReservasApp.Models
{
    public class EstadoReserva
    {
        public int Id { get; set; }

        public required string Nombre { get; set; }

        public ICollection<Reserva> Reservas { get; set; }
            = new List<Reserva>();
    }
}