using System.ComponentModel.DataAnnotations;

namespace ReservasApp.ViewModels
{
    public class ReservaSeleccionViewModel
    {
        public int SedeId { get; set; }

        public string NombreSede { get; set; } = string.Empty;

        [Required]
        public DateTime? FechaIngreso { get; set; }

        [Required]
        public DateTime? FechaSalida { get; set; }

        [Required(ErrorMessage = "La cantidad de personas es obligatoria para reservar.")]
        [Range(1, 20, ErrorMessage = "La cantidad de personas debe estar entre 1 y 20.")]
        [Display(Name = "Personas para la reserva")]
        public int? PersonasReserva { get; set; }

        [Range(1, 10)]
        public int? CantidadHabitaciones { get; set; }

        public bool IncluyeLavanderia { get; set; }

        public string? Observaciones { get; set; }

        public List<int> AlojamientoIds { get; set; } = new();
    }
}