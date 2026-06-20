using System.ComponentModel.DataAnnotations;

namespace ReservasApp.ViewModels
{
    public class ReservaConsultaViewModel
    {
        public int SedeId { get; set; }

        public string NombreSede { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de ingreso es obligatoria.")]
        [Display(Name = "Fecha Ingreso")]
        public DateTime? FechaIngreso { get; set; }

        [Required(ErrorMessage = "La fecha de salida es obligatoria.")]
        [Display(Name = "Fecha Salida")]
        public DateTime? FechaSalida { get; set; }

        [Range(1, 20, ErrorMessage = "La cantidad de personas debe estar entre 1 y 20.")]
        [Display(Name = "Cantidad Personas")]
        public int? CantidadPersonas { get; set; }

        [Range(1, 10, ErrorMessage = "La cantidad de habitaciones debe estar entre 1 y 10.")]
        [Display(Name = "Cantidad Habitaciones")]
        public int? CantidadHabitaciones { get; set; }
    }
}
