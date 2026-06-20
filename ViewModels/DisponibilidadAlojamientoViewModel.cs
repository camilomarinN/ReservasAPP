namespace ReservasApp.ViewModels
{
    public class DisponibilidadAlojamientoViewModel
    {
        public int AlojamientoId { get; set; }

        public int SedeId { get; set; }

        public string Sede { get; set; } = string.Empty;

        public string Ciudad { get; set; } = string.Empty;

        public string TipoSede { get; set; } = string.Empty;

        public string Alojamiento { get; set; } = string.Empty;

        public string TipoAlojamiento { get; set; } = string.Empty;

        public int CapacidadMaxima { get; set; }

        public int CantidadHabitaciones { get; set; }

        public int CantidadBanos { get; set; }

        public string? Descripcion { get; set; }

        public decimal? TarifaOrdinaria { get; set; }

        public decimal? PersonaAdicionalOrdinaria { get; set; }

        public decimal? TarifaEspecial { get; set; }

        public decimal? PersonaAdicionalEspecial { get; set; }

        public bool TieneTarifa => TarifaOrdinaria.HasValue || TarifaEspecial.HasValue;
    }
}
