using Microsoft.EntityFrameworkCore;
using ReservasApp.Data;
using ReservasApp.Models;
using ReservasApp.Repositories.Interfaces;

namespace ReservasApp.Repositories
{
    public class TarifaRepository : ITarifaRepository
    {
        private readonly AppDbContext _context;

        public TarifaRepository(
            AppDbContext context
        )
        {
            _context = context;
        }

        public async Task<List<Tarifa>> ObtenerTodasAsync()
        {
            return await _context.Tarifas
                .Include(t => t.Sede)
                .Include(t => t.Alojamiento)
                .Include(t => t.Temporada)
                .Include(t => t.TipoTarifa)
                .OrderBy(t => t.Sede.Nombre)
                .ThenBy(t => t.Alojamiento != null ? t.Alojamiento.Nombre : "")
                .ToListAsync();
        }

        public async Task<Tarifa?> ObtenerPorIdAsync(
            int id
        )
        {
            return await _context.Tarifas
                .Include(t => t.Sede)
                .Include(t => t.Alojamiento)
                .Include(t => t.Temporada)
                .Include(t => t.TipoTarifa)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task CrearAsync(
            Tarifa tarifa
        )
        {
            await _context.Tarifas.AddAsync(tarifa);

            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(
            Tarifa tarifa
        )
        {
            _context.Tarifas.Update(tarifa);

            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExisteDuplicadaAsync(
            Tarifa tarifa
        )
        {
            return await _context.Tarifas.AnyAsync(t =>
                t.Id != tarifa.Id
                && t.SedeId == tarifa.SedeId
                && t.AlojamientoId == tarifa.AlojamientoId
                && t.TemporadaId == tarifa.TemporadaId
                && t.TipoTarifaId == tarifa.TipoTarifaId
                && t.CantidadPersonasMin == tarifa.CantidadPersonasMin
                && t.CantidadPersonasMax == tarifa.CantidadPersonasMax
                && t.EsTarifaEspecial == tarifa.EsTarifaEspecial
                && t.Activo
            );
        }

        public async Task<List<Sede>> ObtenerSedesAsync()
        {
            return await _context.Sedes
                .Where(s => s.Activo)
                .OrderBy(s => s.Nombre)
                .ToListAsync();
        }

        public async Task<List<Alojamiento>> ObtenerAlojamientosAsync()
        {
            return await _context.Alojamientos
                .Where(a => a.Activo)
                .OrderBy(a => a.Nombre)
                .ToListAsync();
        }

        public async Task<List<TipoTarifa>> ObtenerTiposTarifaAsync()
        {
            return await _context.TiposTarifa
                .OrderBy(t => t.Nombre)
                .ToListAsync();
        }

        public async Task<List<Temporada>> ObtenerTemporadasAsync()
        {
            return await _context.Temporadas
                .Where(t => t.Activo)
                .OrderBy(t => t.Nombre)
                .ToListAsync();
        }

        public async Task<bool> ExisteTarifaDuplicadaAsync(Tarifa tarifa)
        {
            return await _context.Tarifas.AnyAsync(t =>
                t.Id != tarifa.Id
                && t.SedeId == tarifa.SedeId
                && t.AlojamientoId == tarifa.AlojamientoId
                && t.TipoTarifaId == tarifa.TipoTarifaId
                && t.EsTarifaEspecial == tarifa.EsTarifaEspecial
                && t.TemporadaId == tarifa.TemporadaId
                && t.CantidadPersonasMin == tarifa.CantidadPersonasMin
                && t.CantidadPersonasMax == tarifa.CantidadPersonasMax
                && t.Activo
            );
        }
    }
}