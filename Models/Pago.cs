namespace ReservasApp.Models
{
    public class Pago
    {
        public int Id { get; set; }

        public int ReservaId { get; set; }

        public DateTime? FechaPago { get; set; }

        public decimal Valor { get; set; }

        public string EstadoPago { get; set; } = "Pendiente";

        public string? ReferenciaPago { get; set; }

        public string? ComprobanteUrl { get; set; }

        public Reserva Reserva { get; set; } = null!;
    }
}
