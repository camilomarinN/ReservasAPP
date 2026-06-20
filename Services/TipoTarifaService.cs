using ReservasApp.Models;
using ReservasApp.Repositories.Interfaces;
using ReservasApp.Services.Interfaces;

namespace ReservasApp.Services
{
    public class TipoTarifaService : ITipoTarifaService
    {
        private readonly ITipoTarifaRepository _tipoTarifaRepository;

        public TipoTarifaService(
            ITipoTarifaRepository tipoTarifaRepository
        )
        {
            _tipoTarifaRepository = tipoTarifaRepository;
        }

        public async Task<List<TipoTarifa>> ObtenerTodosAsync()
        {
            return await _tipoTarifaRepository
                .ObtenerTodosAsync();
        }
    }
}