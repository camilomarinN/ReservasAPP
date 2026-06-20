using ReservasApp.Models;
using ReservasApp.Repositories.Interfaces;
using ReservasApp.Services.Interfaces;

namespace ReservasApp.Services
{
    public class SedeService : ISedeService
    {
        private readonly ISedeRepository _sedeRepository;

        public SedeService(ISedeRepository sedeRepository)
        {
            _sedeRepository = sedeRepository;
        }

        public async Task<List<Sede>> ObtenerTodasAsync() =>
            await _sedeRepository.ObtenerTodasAsync();

        public async Task<Sede?> ObtenerPorIdAsync(int id) =>
            await _sedeRepository.ObtenerPorIdAsync(id);

        public async Task CrearAsync(Sede sede)
        {
            ValidarSede(sede);
            sede.Activo = true;
            await _sedeRepository.CrearAsync(sede);
        }

        public async Task ActualizarAsync(Sede sede)
        {
            ValidarSede(sede);
            await _sedeRepository.ActualizarAsync(sede);
        }

        public async Task CambiarEstadoAsync(int id)
        {
            var sede = await _sedeRepository.ObtenerPorIdAsync(id)
                ?? throw new Exception("La sede no existe.");
            sede.Activo = !sede.Activo;
            await _sedeRepository.ActualizarAsync(sede);
        }

        private static void ValidarSede(Sede sede)
        {
            if (string.IsNullOrWhiteSpace(sede.Nombre))
                throw new Exception("El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(sede.Ciudad))
                throw new Exception("La ciudad es obligatoria.");
            if (string.IsNullOrWhiteSpace(sede.Tipo))
                throw new Exception("El tipo es obligatorio.");
            if (sede.CapacidadTotal <= 0)
                throw new Exception("La capacidad total debe ser mayor a cero.");
        }
    }
}