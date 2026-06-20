using ReservasApp.Models;

namespace ReservasApp.Services.Interfaces
{
    public interface ITipoTarifaService
    {
        Task<List<TipoTarifa>> ObtenerTodosAsync();
    }
}