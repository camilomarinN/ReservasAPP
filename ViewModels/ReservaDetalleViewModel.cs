using ReservasApp.Models;

namespace ReservasApp.ViewModels
{
    public class ReservaDetalleViewModel
    {
        public Reserva Reserva { get; set; } = null!;

        public string Sede { get; set; } = string.Empty;

        public List<string> Alojamientos { get; set; } = new();

        public int CantidadNoches =>
            (Reserva.FechaSalida - Reserva.FechaIngreso).Days;

        public bool PuedeCancelar =>
            Reserva.EstadoReserva.Nombre != "Cancelada";
    }
}