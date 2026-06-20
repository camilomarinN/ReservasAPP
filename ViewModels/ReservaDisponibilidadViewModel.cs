namespace ReservasApp.ViewModels
{
    public class ReservaDisponibilidadViewModel
    {
        public ReservaConsultaViewModel Consulta { get; set; } = new();

        public List<DisponibilidadAlojamientoViewModel> Alojamientos { get; set; } = new();

        public string? MensajeError { get; set; }

        public int TotalDisponibles => Alojamientos.Count;

        public bool HayDisponibilidad => Alojamientos.Any();
    }
}
