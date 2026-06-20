using ReservasApp.Models;
using ReservasApp.Repositories.Interfaces;
using ReservasApp.Services.Interfaces;

namespace ReservasApp.Services
{
    public class TarifaService : ITarifaService
    {
        private readonly ITarifaRepository _tarifaRepository;

        public TarifaService(
            ITarifaRepository tarifaRepository
        )
        {
            _tarifaRepository = tarifaRepository;
        }

        public async Task<List<Tarifa>> ObtenerTodasAsync()
        {
            return await _tarifaRepository.ObtenerTodasAsync();
        }

        public async Task<Tarifa?> ObtenerPorIdAsync(
            int id
        )
        {
            return await _tarifaRepository.ObtenerPorIdAsync(id);
        }

        public async Task CrearAsync(
            Tarifa tarifa
        )
        {
            await ValidarTarifaAsync(tarifa);

            await _tarifaRepository.CrearAsync(tarifa);
        }

        public async Task ActualizarAsync(
            Tarifa tarifa
        )
        {
            await ValidarTarifaAsync(tarifa);

            await _tarifaRepository.ActualizarAsync(tarifa);
        }

        public async Task<List<Sede>> ObtenerSedesAsync()
        {
            return await _tarifaRepository.ObtenerSedesAsync();
        }

        public async Task<List<Alojamiento>> ObtenerAlojamientosAsync()
        {
            return await _tarifaRepository.ObtenerAlojamientosAsync();
        }

        public async Task<List<TipoTarifa>> ObtenerTiposTarifaAsync()
        {
            return await _tarifaRepository.ObtenerTiposTarifaAsync();
        }

        public async Task<List<Temporada>> ObtenerTemporadasAsync()
        {
            return await _tarifaRepository.ObtenerTemporadasAsync();
        }

        private async Task ValidarTarifaAsync(
            Tarifa tarifa
        )
        {
            if (tarifa.Precio <= 0)
            {
                throw new Exception(
                    "El precio debe ser mayor a cero."
                );
            }

            if (
                tarifa.CantidadPersonasMin >
                tarifa.CantidadPersonasMax
            )
            {
                throw new Exception(
                    "La cantidad mínima no puede ser mayor a la máxima."
                );
            }

            var esServicio = tarifa.TipoTarifa != null && tarifa.TipoTarifa.Nombre.Trim().ToLower() == "servicio adicional";

            if (esServicio)
            {
                tarifa.AlojamientoId = null;
                tarifa.TemporadaId = null;
                tarifa.EsTarifaEspecial = false;
                tarifa.CantidadPersonasMin = 1;
                tarifa.CantidadPersonasMax = 99;
                tarifa.PrecioPersonaAdicional = null;
            }
            else
            {
                if (!tarifa.AlojamientoId.HasValue)
                {
                    throw new Exception(
                        "Debe seleccionar un alojamiento."
                    );
                }
            }

            var existeDuplicada =
                await _tarifaRepository
                    .ExisteDuplicadaAsync(tarifa);

            if (existeDuplicada)
            {
                throw new Exception(
                    "Ya existe una tarifa con la misma configuración."
                );
            }
        }

        public async Task<bool> ExisteTarifaDuplicadaAsync(Tarifa tarifa)
        {
            return await _tarifaRepository.ExisteTarifaDuplicadaAsync(tarifa);
        }
        
    }
}