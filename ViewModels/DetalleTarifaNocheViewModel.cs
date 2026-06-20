namespace ReservasApp.ViewModels {
  public class DetalleTarifaNocheViewModel {
    public DateTime Fecha { get; set; }
    public string DiaSemana => Fecha.ToString("dddd");
    public string TipoTarifa { get; set; } = string.Empty;
    public string Motivo { get; set; } = string.Empty;
    public string? Temporada { get; set; }
    public bool EsFestivo { get; set; }
    public decimal ValorNoche { get; set; }
  }
}