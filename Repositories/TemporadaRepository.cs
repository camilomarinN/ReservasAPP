using Microsoft.EntityFrameworkCore;
using ReservasApp.Data;
using ReservasApp.Models;
using ReservasApp.Repositories.Interfaces;

namespace ReservasApp.Repositories
{
    public class TemporadaRepository : ITemporadaRepository
    {
        private readonly AppDbContext _context;

        public TemporadaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Temporada>> ObtenerTodasAsync()
        {
            return await _context.Temporadas
                .OrderByDescending(t => t.FechaInicio)
                .ToListAsync();
        }

        public async Task<Temporada?> ObtenerPorIdAsync(int id)
        {
            return await _context.Temporadas
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task CrearAsync(Temporada temporada)
        {
            await _context.Temporadas.AddAsync(temporada);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Temporada temporada)
        {
            _context.Temporadas.Update(temporada);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExisteCruceFechasAsync(Temporada temporada)
        {
            return await _context.Temporadas
                .AnyAsync(t =>
                    t.Id != temporada.Id
                    && t.Activo
                    && (
                        temporada.FechaInicio <= t.FechaFin
                        && temporada.FechaFin >= t.FechaInicio
                    )
                );
        }
    }
}