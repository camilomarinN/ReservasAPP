using ReservasApp.Models;

namespace ReservasApp.Services.Interfaces
{
    public interface ISedeService
    {
        Task<List<Sede>> ObtenerTodasAsync();
        Task<Sede?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Sede sede);
        Task ActualizarAsync(Sede sede);
        Task CambiarEstadoAsync(int id);
    }
}