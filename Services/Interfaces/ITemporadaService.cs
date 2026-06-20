using ReservasApp.Models;

namespace ReservasApp.Services.Interfaces
{
    public interface ITemporadaService
    {
        Task<List<Temporada>> ObtenerTodasAsync();

        Task<Temporada?> ObtenerPorIdAsync(int id);

        Task CrearAsync(Temporada temporada);

        Task ActualizarAsync(Temporada temporada);
        
        Task<bool> ExisteCruceFechasAsync(Temporada temporada);
    }
}