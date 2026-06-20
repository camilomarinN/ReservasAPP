using Microsoft.EntityFrameworkCore;
using ReservasApp.Data;
using ReservasApp.Models;
using ReservasApp.Repositories.Interfaces;

namespace ReservasApp.Repositories
{
    public class SedeRepository : ISedeRepository
    {
        private readonly AppDbContext _context;

        public SedeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Sede>> ObtenerTodasAsync() =>
            await _context.Sedes.OrderBy(s => s.Nombre).ToListAsync();

        public async Task<Sede?> ObtenerPorIdAsync(int id) =>
            await _context.Sedes.FirstOrDefaultAsync(s => s.Id == id);

        public async Task CrearAsync(Sede sede)
        {
            _context.Sedes.Add(sede);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Sede sede)
        {
            _context.Sedes.Update(sede);
            await _context.SaveChangesAsync();
        }
    }
}