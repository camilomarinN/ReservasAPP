using ReservasApp.Models;
using ReservasApp.Repositories.Interfaces;
using ReservasApp.Services.Interfaces;

namespace ReservasApp.Services
{
    public class AlojamientoService : IAlojamientoService
    {
        private readonly IAlojamientoRepository _alojamientoRepository;

        public AlojamientoService(IAlojamientoRepository alojamientoRepository)
        {
            _alojamientoRepository = alojamientoRepository;
        }

        public async Task<List<Alojamiento>> ObtenerTodosAsync() =>
            await _alojamientoRepository.ObtenerTodosAsync();

        public async Task<Alojamiento?> ObtenerPorIdAsync(int id) =>
            await _alojamientoRepository.ObtenerPorIdAsync(id);

        public async Task CrearAsync(Alojamiento alojamiento)
        {
            Validar(alojamiento);
            alojamiento.Activo = true;
            await _alojamientoRepository.CrearAsync(alojamiento);
        }

        public async Task ActualizarAsync(Alojamiento alojamiento)
        {
            Validar(alojamiento);
            await _alojamientoRepository.ActualizarAsync(alojamiento);
        }

        public async Task CambiarEstadoAsync(int id)
        {
            var alojamiento = await _alojamientoRepository.ObtenerPorIdAsync(id)
                ?? throw new Exception("El alojamiento no existe.");
            alojamiento.Activo = !alojamiento.Activo;
            await _alojamientoRepository.ActualizarAsync(alojamiento);
        }

        private static void Validar(Alojamiento a)
        {
            if (string.IsNullOrWhiteSpace(a.Nombre))
                throw new Exception("El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(a.TipoAlojamiento))
                throw new Exception("El tipo de alojamiento es obligatorio.");
            if (a.SedeId <= 0)
                throw new Exception("Debe seleccionar una sede.");
            if (a.CapacidadMaxima <= 0)
                throw new Exception("La capacidad máxima debe ser mayor a cero.");
            if (a.CantidadHabitaciones <= 0)
                throw new Exception("La cantidad de habitaciones debe ser mayor a cero.");
        }
    }
}