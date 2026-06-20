using ReservasApp.Models;

namespace ReservasApp.Repositories.Interfaces
{
    public interface ITemporadaRepository
    {
        Task<List<Temporada>> ObtenerTodasAsync();

        Task<Temporada?> ObtenerPorIdAsync(int id);

        Task CrearAsync(Temporada temporada);

        Task ActualizarAsync(Temporada temporada);

        Task<bool> ExisteCruceFechasAsync(Temporada temporada);
    }
}