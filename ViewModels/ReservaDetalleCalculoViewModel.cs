namespace ReservasApp.ViewModels {
  public class ReservaDetalleCalculoViewModel {
    public int AlojamientoId { get; set; }
    public string Sede { get; set; } = string.Empty;
    public string Alojamiento { get; set; } = string.Empty;
    public int CapacidadMaxima { get; set; }
    public int PersonasAdicionales { get; set; }
    public decimal ValorPersonasAdicionales { get; set; }
    public int PersonasAsignadas { get; set; }
    public int CantidadNoches { get; set; }
    public decimal PrecioNoche { get; set; }
    public decimal Subtotal { get; set; }
    public int NochesOrdinarias { get; set; }
    public int NochesEspeciales { get; set; }
    public bool TieneTemporadaAlta =>
        DetalleNoches.Any(d => d.Temporada != null);
    public List<DetalleTarifaNocheViewModel> DetalleNoches { get; set; } =
        new();
  }
}