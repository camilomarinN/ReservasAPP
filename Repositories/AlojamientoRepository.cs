using Microsoft.EntityFrameworkCore;
using ReservasApp.Data;
using ReservasApp.Models;
using ReservasApp.Repositories.Interfaces;

namespace ReservasApp.Repositories
{
    public class AlojamientoRepository : IAlojamientoRepository
    {
        private readonly AppDbContext _context;

        public AlojamientoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Alojamiento>> ObtenerTodosAsync() =>
            await _context.Alojamientos
                .Include(a => a.Sede)
                .OrderBy(a => a.Sede.Nombre)
                .ThenBy(a => a.Nombre)
                .ToListAsync();

        public async Task<Alojamiento?> ObtenerPorIdAsync(int id) =>
            await _context.Alojamientos
                .Include(a => a.Sede)
                .FirstOrDefaultAsync(a => a.Id == id);

        public async Task CrearAsync(Alojamiento alojamiento)
        {
            _context.Alojamientos.Add(alojamiento);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Alojamiento alojamiento)
        {
            _context.Alojamientos.Update(alojamiento);
            await _context.SaveChangesAsync();
        }
    }
}