using System.ComponentModel.DataAnnotations;

namespace ReservasApp.ViewModels
{
    public class TarifaFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una sede.")]
        public int SedeId { get; set; }

        public int? AlojamientoId { get; set; }
        public int? TemporadaId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un tipo de tarifa.")]
        public int TipoTarifaId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Las personas mínimas deben ser mayor a cero.")]
        public int CantidadPersonasMin { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Las personas máximas deben ser mayor a cero.")]
        public int CantidadPersonasMax { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a cero.")]
        public decimal Precio { get; set; }

        public decimal? PrecioPersonaAdicional { get; set; }
        public bool EsTarifaEspecial { get; set; }
        public bool Activo { get; set; } = true;
    }
}