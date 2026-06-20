using System.ComponentModel.DataAnnotations;

namespace ReservasApp.Models
{
    public class Temporada
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = null!;

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        public bool EsTemporadaAlta { get; set; }

        public bool Activo { get; set; } = true;
    }
}