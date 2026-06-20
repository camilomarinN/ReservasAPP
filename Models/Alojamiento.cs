namespace ReservasApp.Models
{
    public class Alojamiento
    {
        public int Id { get; set; }

        public int SedeId { get; set; }

        public required string Nombre { get; set; }

        public required string TipoAlojamiento { get; set; }

        public int CapacidadMaxima { get; set; }

        public int CapacidadVisitas { get; set; }

        public int CantidadHabitaciones { get; set; }

        public int CantidadBanos { get; set; }

        public bool TieneBano { get; set; }

        public bool TieneCocina { get; set; }

        public bool TieneNevera { get; set; }

        public bool TieneTelevisor { get; set; }

        public bool TieneTerraza { get; set; }

        public bool TieneParqueadero { get; set; }

        public string? Descripcion { get; set; }

        public bool Activo { get; set; }

        public Sede Sede { get; set; } = null!;

        public ICollection<Tarifa> Tarifas { get; set; }
            = new List<Tarifa>();

        public ICollection<ReservaAlojamiento> ReservaAlojamientos { get; set; }
            = new List<ReservaAlojamiento>();
    }
}
