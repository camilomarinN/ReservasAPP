namespace ReservasApp.Models {
  public class Tarifa {
    public int Id { get; set; }
    public int SedeId { get; set; }
    public int? AlojamientoId { get; set; }
    public int? TemporadaId { get; set; }
    public int TipoTarifaId { get; set; }
    public int CantidadPersonasMin { get; set; }
    public int CantidadPersonasMax { get; set; }
    public decimal Precio { get; set; }
    public decimal? PrecioPersonaAdicional { get; set; }
    public bool EsTarifaEspecial { get; set; }
    public bool Activo { get; set; }
    public Sede Sede { get; set; } = null!;
    public Alojamiento? Alojamiento { get; set; }
    public Temporada? Temporada { get; set; }
    public TipoTarifa TipoTarifa { get; set; } = null!;
  }
}