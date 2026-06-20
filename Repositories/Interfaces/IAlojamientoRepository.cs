using ReservasApp.Models;

namespace ReservasApp.Repositories.Interfaces
{
    public interface IAlojamientoRepository
    {
        Task<List<Alojamiento>> ObtenerTodosAsync();
        Task<Alojamiento?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Alojamiento alojamiento);
        Task ActualizarAsync(Alojamiento alojamiento);
    }
}