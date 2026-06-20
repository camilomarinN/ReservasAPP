namespace ReservasApp.ViewModels {
  public class ReservaConfirmacionViewModel {
    public ReservaSeleccionViewModel Seleccion { get; set; } = new();
    public List<ReservaDetalleCalculoViewModel> Detalles { get; set; } = new();
    public int CapacidadSeleccionada => Detalles.Sum(d => d.CapacidadMaxima);
    public int CantidadNoches => Detalles.FirstOrDefault()?.CantidadNoches ?? 0;
    public decimal SubtotalAlojamientos => Detalles.Sum(d => d.Subtotal);
    public decimal ValorLavanderia { get; set; }
    public decimal Total => SubtotalAlojamientos + ValorLavanderia;
  }
}