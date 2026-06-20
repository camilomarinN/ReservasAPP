using System.ComponentModel.DataAnnotations;

namespace ReservasApp.ViewModels
{
    public class AlojamientoFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una sede.")]
        public int SedeId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El tipo de alojamiento es obligatorio.")]
        [StringLength(100)]
        public string TipoAlojamiento { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "La capacidad máxima debe ser mayor a cero.")]
        public int CapacidadMaxima { get; set; }

        [Range(0, int.MaxValue)]
        public int CapacidadVisitas { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad de habitaciones debe ser mayor a cero.")]
        public int CantidadHabitaciones { get; set; }

        [Range(0, int.MaxValue)]
        public int CantidadBanos { get; set; }

        public bool TieneBano { get; set; }
        public bool TieneCocina { get; set; }
        public bool TieneNevera { get; set; }
        public bool TieneTelevisor { get; set; }
        public bool TieneTerraza { get; set; }
        public bool TieneParqueadero { get; set; }
        public string? Descripcion { get; set; }
        public bool Activo { get; set; } = true;
    }
}