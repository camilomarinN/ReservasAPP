using ReservasApp.Models;

namespace ReservasApp.Repositories.Interfaces
{
    public interface ITarifaRepository
    {
        Task<List<Tarifa>> ObtenerTodasAsync();

        Task<Tarifa?> ObtenerPorIdAsync(int id);

        Task CrearAsync(Tarifa tarifa);

        Task ActualizarAsync(Tarifa tarifa);

        Task<bool> ExisteDuplicadaAsync(Tarifa tarifa);

        Task<List<Sede>> ObtenerSedesAsync();

        Task<List<Alojamiento>> ObtenerAlojamientosAsync();

        Task<List<TipoTarifa>> ObtenerTiposTarifaAsync();

        Task<List<Temporada>> ObtenerTemporadasAsync();

        Task<bool> ExisteTarifaDuplicadaAsync(Tarifa tarifa);
    }
}