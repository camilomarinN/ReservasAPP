using ReservasApp.Models;
using ReservasApp.ViewModels;

namespace ReservasApp.Repositories.Interfaces
{
    public interface IReservaRepository
    {
        Task<Reserva?> ObtenerPorIdAsync(int id);

        Task<List<Reserva>> ObtenerPorUsuarioAsync(int usuarioId);

        Task<List<Reserva>> ObtenerTodasAsync();

        Task CrearAsync(Reserva reserva);

        Task ActualizarAsync(Reserva reserva);

        Task<bool> EstaAlojamientoDisponibleAsync(
            int alojamientoId,
            DateTime fechaIngreso,
            DateTime fechaSalida,
            int? reservaIdExcluida = null
        );

        Task<List<DisponibilidadAlojamientoViewModel>> ConsultarDisponibilidadAsync(
            DateTime fechaIngreso,
            DateTime fechaSalida,
            int? sedeId,
            int? cantidadPersonas,
            int? cantidadHabitaciones
        );

        Task<List<Alojamiento>> ObtenerAlojamientosPorIdsAsync(IEnumerable<int> alojamientoIds);

        Task<int> ObtenerEstadoReservaIdAsync(string nombre);

        Task<ReservaDetalleCalculoViewModel> CalcularTarifaAsync(
            int alojamientoId,
            DateTime fechaIngreso,
            DateTime fechaSalida,
            int cantidadPersonas
        );

        Task<decimal> ObtenerValorLavanderiaAsync(int sedeId);

        Task CancelarAsync(Reserva reserva);
    }
}
