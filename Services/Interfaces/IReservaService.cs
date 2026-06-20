using ReservasApp.Models;
using ReservasApp.ViewModels;

namespace ReservasApp.Services.Interfaces
{
    public interface IReservaService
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

        Task<ReservaConfirmacionViewModel> PrepararReservaAsync(ReservaSeleccionViewModel seleccion);

        Task<int> CrearDesdeSeleccionAsync(int usuarioId, ReservaSeleccionViewModel seleccion);

        Task CancelarAsync(int reservaId, int usuarioId);
    }
}
