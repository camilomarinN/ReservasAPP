namespace ReservasApp.Models
{
    public class ReservaAlojamiento
    {
        public int Id { get; set; }

        public int ReservaId { get; set; }

        public int AlojamientoId { get; set; }

        public decimal PrecioNoche { get; set; }

        public int CantidadNoches { get; set; }

        public decimal Subtotal { get; set; }

        public Reserva Reserva { get; set; } = null!;

        public Alojamiento Alojamiento { get; set; } = null!;
    }
}
