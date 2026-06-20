namespace ReservasApp.Models
{
    public class Sede
    {
        public int Id { get; set; }

        public required string Nombre { get; set; }

        public required string Ciudad { get; set; }

        public required string Tipo { get; set; }

        public int CapacidadTotal { get; set; }

        public string? Direccion { get; set; }

        public string? Descripcion { get; set; }

        public string? Servicios { get; set; }

        public string? ImagenUrl { get; set; }

        public bool Activo { get; set; }

        public ICollection<Alojamiento> Alojamientos { get; set; }
            = new List<Alojamiento>();

        public ICollection<Tarifa> Tarifas { get; set; }
            = new List<Tarifa>();
    }
}
