using ReservasApp.Models;

namespace ReservasApp.Services.Interfaces
{
    public interface IAlojamientoService
    {
        Task<List<Alojamiento>> ObtenerTodosAsync();
        Task<Alojamiento?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Alojamiento alojamiento);
        Task ActualizarAsync(Alojamiento alojamiento);
        Task CambiarEstadoAsync(int id);
    }
}