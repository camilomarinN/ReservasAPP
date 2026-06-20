namespace ReservasApp.Models
{
    public class TipoTarifa
    {
        public int Id { get; set; }

        public required string Nombre { get; set; }

        public string? Descripcion { get; set; }

        public ICollection<Tarifa> Tarifas { get; set; }
            = new List<Tarifa>();
    }
}