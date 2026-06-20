using ReservasApp.Models;

namespace ReservasApp.Repositories.Interfaces
{
    public interface ISedeRepository
    {
        Task<List<Sede>> ObtenerTodasAsync();
        Task<Sede?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Sede sede);
        Task ActualizarAsync(Sede sede);
    }
}