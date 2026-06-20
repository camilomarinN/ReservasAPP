using Microsoft.EntityFrameworkCore;
using ReservasApp.Data;
using ReservasApp.Models;
using ReservasApp.Repositories.Interfaces;

namespace ReservasApp.Repositories
{
    public class TipoTarifaRepository : ITipoTarifaRepository
    {
        private readonly AppDbContext _context;

        public TipoTarifaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TipoTarifa>> ObtenerTodosAsync()
        {
            return await _context.TiposTarifa
                .OrderBy(t => t.Nombre)
                .ToListAsync();
        }
    }
}