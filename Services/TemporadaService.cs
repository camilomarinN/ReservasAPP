using ReservasApp.Models;
using ReservasApp.Repositories.Interfaces;
using ReservasApp.Services.Interfaces;

namespace ReservasApp.Services
{
    public class TemporadaService : ITemporadaService
    {
        private readonly ITemporadaRepository _temporadaRepository;

        public TemporadaService(
            ITemporadaRepository temporadaRepository
        )
        {
            _temporadaRepository = temporadaRepository;
        }

        public async Task<List<Temporada>> ObtenerTodasAsync()
        {
            return await _temporadaRepository.ObtenerTodasAsync();
        }

        public async Task<Temporada?> ObtenerPorIdAsync(int id)
        {
            return await _temporadaRepository.ObtenerPorIdAsync(id);
        }

        public async Task CrearAsync(Temporada temporada)
        {
            ValidarTemporada(temporada);

            await _temporadaRepository.CrearAsync(temporada);
        }

        public async Task ActualizarAsync(Temporada temporada)
        {
            ValidarTemporada(temporada);

            await _temporadaRepository.ActualizarAsync(temporada);
        }

        private static void ValidarTemporada(Temporada temporada)
        {
            if (temporada.FechaFin < temporada.FechaInicio)
            {
                throw new Exception(
                    "La fecha fin debe ser mayor o igual a la fecha inicio."
                );
            }
        }

        public async Task<bool> ExisteCruceFechasAsync(Temporada temporada)
        {
            return await _temporadaRepository.ExisteCruceFechasAsync(temporada);
        }
    }
}