using ReservasApp.Models;

namespace ReservasApp.Repositories.Interfaces
{
    public interface ITipoTarifaRepository
    {
        Task<List<TipoTarifa>> ObtenerTodosAsync();
    }
}