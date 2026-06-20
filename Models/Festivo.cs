namespace ReservasApp.Models
{
    public class Festivo
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        public required string Nombre { get; set; }
    }
}
