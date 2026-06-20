using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ReservasApp.Data;
using ReservasApp.Models;
using ReservasApp.Repositories.Interfaces;
using ReservasApp.ViewModels;
using System.Data;

namespace ReservasApp.Repositories
{
    public class ReservaRepository : IReservaRepository
    {
        private readonly AppDbContext _context;

        public ReservaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Reserva?> ObtenerPorIdAsync(int id)
        {
            return await _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.EstadoReserva)
                .Include(r => r.ReservaAlojamientos)
                    .ThenInclude(ra => ra.Alojamiento)
                        .ThenInclude(a => a.Sede)
                .Include(r => r.Pagos)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<Reserva>> ObtenerPorUsuarioAsync(int usuarioId)
        {
            return await _context.Reservas
                .Include(r => r.EstadoReserva)
                .Include(r => r.ReservaAlojamientos)
                    .ThenInclude(ra => ra.Alojamiento)
                        .ThenInclude(a => a.Sede)
                .Where(r => r.UsuarioId == usuarioId)
                .OrderByDescending(r => r.FechaReserva)
                .ToListAsync();
        }

        public async Task<List<Reserva>> ObtenerTodasAsync()
        {
            return await _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.EstadoReserva)
                .Include(r => r.ReservaAlojamientos)
                    .ThenInclude(ra => ra.Alojamiento)
                        .ThenInclude(a => a.Sede)
                .OrderByDescending(r => r.FechaReserva)
                .ToListAsync();
        }

        public async Task CrearAsync(Reserva reserva)
        {
            await _context.Reservas.AddAsync(reserva);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Reserva reserva)
        {
            _context.Reservas.Update(reserva);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> EstaAlojamientoDisponibleAsync(
            int alojamientoId,
            DateTime fechaIngreso,
            DateTime fechaSalida,
            int? reservaIdExcluida = null
        )
        {
            return !await _context.ReservaAlojamientos
                .AnyAsync(ra =>
                    ra.AlojamientoId == alojamientoId
                    && (!reservaIdExcluida.HasValue || ra.ReservaId != reservaIdExcluida.Value)
                    && ra.Reserva.EstadoReserva.Nombre != "Cancelada"
                    && fechaIngreso < ra.Reserva.FechaSalida
                    && fechaSalida > ra.Reserva.FechaIngreso
                );
        }

        public async Task<List<DisponibilidadAlojamientoViewModel>> ConsultarDisponibilidadAsync(
            DateTime fechaIngreso,
            DateTime fechaSalida,
            int? sedeId,
            int? cantidadPersonas,
            int? cantidadHabitaciones
        )
        {
            var alojamientos = await EjecutarDisponibilidadAsync(
                fechaIngreso,
                fechaSalida,
                sedeId,
                null
            );

            if (!CumpleCapacidadSolicitada(
                alojamientos,
                cantidadPersonas,
                cantidadHabitaciones
            ))
            {
                return new List<DisponibilidadAlojamientoViewModel>();
            }

            foreach (var alojamiento in alojamientos)
            {
                await CargarTarifasAsync(
                    alojamiento,
                    fechaIngreso,
                    cantidadPersonas.GetValueOrDefault(1)
                );
            }

            return alojamientos;
        }

        private static bool CumpleCapacidadSolicitada(
            List<DisponibilidadAlojamientoViewModel> alojamientos,
            int? cantidadPersonas,
            int? cantidadHabitaciones
        )
        {
            if (cantidadHabitaciones.HasValue && alojamientos.Count < cantidadHabitaciones.Value)
            {
                return false;
            }

            if (!cantidadPersonas.HasValue)
            {
                return true;
            }

            var alojamientosEvaluados = alojamientos
                .OrderByDescending(a => a.CapacidadMaxima)
                .Take(cantidadHabitaciones ?? alojamientos.Count);

            return alojamientosEvaluados.Sum(a => a.CapacidadMaxima) >= cantidadPersonas.Value;
        }

        private async Task<List<DisponibilidadAlojamientoViewModel>> EjecutarDisponibilidadAsync(
            DateTime fechaIngreso,
            DateTime fechaSalida,
            int? sedeId,
            int? cantidadPersonas
        )
        {
            var alojamientos = new List<DisponibilidadAlojamientoViewModel>();
            var connection = _context.Database.GetDbConnection();
            var shouldClose = connection.State != ConnectionState.Open;

            if (shouldClose)
            {
                await connection.OpenAsync();
            }

            try
            {
                await using var command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = cantidadPersonas.HasValue
                    ? "SP_ConsultarDisponibilidadPersonas"
                    : "SP_ConsultarDisponibilidad";

                command.Parameters.Add(new SqlParameter("@FechaIngreso", fechaIngreso.Date));
                command.Parameters.Add(new SqlParameter("@FechaSalida", fechaSalida.Date));

                if (cantidadPersonas.HasValue)
                {
                    command.Parameters.Add(new SqlParameter("@CantidadPersonas", cantidadPersonas.Value));
                }

                command.Parameters.Add(new SqlParameter("@SedeId", sedeId.HasValue ? sedeId.Value : DBNull.Value));

                await using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    alojamientos.Add(new DisponibilidadAlojamientoViewModel
                    {
                        AlojamientoId = reader.GetInt32(reader.GetOrdinal("AlojamientoId")),
                        SedeId = reader.GetInt32(reader.GetOrdinal("SedeId")),
                        Sede = reader.GetString(reader.GetOrdinal("Sede")),
                        Ciudad = reader.GetString(reader.GetOrdinal("Ciudad")),
                        TipoSede = reader.GetString(reader.GetOrdinal("TipoSede")),
                        Alojamiento = reader.GetString(reader.GetOrdinal("Alojamiento")),
                        TipoAlojamiento = reader.GetString(reader.GetOrdinal("TipoAlojamiento")),
                        CapacidadMaxima = reader.GetInt32(reader.GetOrdinal("CapacidadMaxima")),
                        CantidadHabitaciones = reader.GetInt32(reader.GetOrdinal("CantidadHabitaciones")),
                        CantidadBanos = reader.GetInt32(reader.GetOrdinal("CantidadBanos")),
                        Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion"))
                            ? null
                            : reader.GetString(reader.GetOrdinal("Descripcion"))
                    });
                }
            }
            finally
            {
                if (shouldClose)
                {
                    await connection.CloseAsync();
                }
            }

            return alojamientos;
        }

        private async Task CargarTarifasAsync(
            DisponibilidadAlojamientoViewModel alojamiento,
            DateTime fechaReferencia,
            int cantidadPersonas
        )
        {
            var connection = _context.Database.GetDbConnection();
            var shouldClose = connection.State != ConnectionState.Open;

            if (shouldClose)
            {
                await connection.OpenAsync();
            }

            try
            {
                await using var command = connection.CreateCommand();

                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "SP_ConsultarTarifas";

                command.Parameters.Add(
                    new SqlParameter("@SedeId", alojamiento.SedeId)
                );

                command.Parameters.Add(
                    new SqlParameter("@FechaReferencia", fechaReferencia.Date)
                );

                command.Parameters.Add(
                    new SqlParameter("@CantidadPersonas", cantidadPersonas)
                );

                command.Parameters.Add(
                    new SqlParameter("@AlojamientoId", alojamiento.AlojamientoId)
                );

                await using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var tipoTarifa = reader.GetString(
                        reader.GetOrdinal("TipoTarifa")
                    );

                    if (tipoTarifa == "Servicio Adicional")
                    {
                        continue;
                    }

                    var precio = reader.GetDecimal(
                        reader.GetOrdinal("Precio")
                    );

                    var esEspecial = reader.GetBoolean(
                        reader.GetOrdinal("EsTarifaEspecial")
                    );

                    var adicionalOrdinal = reader.GetOrdinal(
                        "PrecioPersonaAdicional"
                    );

                    decimal? precioAdicional = null;

                    if (!reader.IsDBNull(adicionalOrdinal))
                    {
                        precioAdicional = reader.GetDecimal(adicionalOrdinal);
                    }

                    if (esEspecial)
                    {
                        alojamiento.TarifaEspecial ??= precio;
                        alojamiento.PersonaAdicionalEspecial ??= precioAdicional;
                    }
                    else
                    {
                        alojamiento.TarifaOrdinaria ??= precio;
                        alojamiento.PersonaAdicionalOrdinaria ??= precioAdicional;
                    }
                }
            }
            finally
            {
                if (shouldClose)
                {
                    await connection.CloseAsync();
                }
            }
        }

        public async Task<List<Alojamiento>> ObtenerAlojamientosPorIdsAsync(IEnumerable<int> alojamientoIds)
        {
            var ids = alojamientoIds.Distinct().ToList();

            return await _context.Alojamientos
                .Include(a => a.Sede)
                .Where(a => ids.Contains(a.Id) && a.Activo)
                .ToListAsync();
        }

        public async Task<int> ObtenerEstadoReservaIdAsync(string nombre)
        {
            var estadoId = await _context.EstadosReserva
                .Where(e => e.Nombre == nombre)
                .Select(e => e.Id)
                .FirstOrDefaultAsync();

            if (estadoId == 0)
            {
                throw new Exception($"No existe el estado de reserva '{nombre}'.");
            }

            return estadoId;
        }

        public async Task<ReservaDetalleCalculoViewModel> CalcularTarifaAsync(
            int alojamientoId,
            DateTime fechaIngreso,
            DateTime fechaSalida,
            int cantidadPersonas
        )
        {
            var connection = _context.Database.GetDbConnection();
            var shouldClose = connection.State != ConnectionState.Open;

            if (shouldClose)
            {
                await connection.OpenAsync();
            }

            try
            {
                await using var command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "SP_CalcularTarifa";

                command.Parameters.Add(new SqlParameter("@AlojamientoId", alojamientoId));
                command.Parameters.Add(new SqlParameter("@FechaIngreso", fechaIngreso.Date));
                command.Parameters.Add(new SqlParameter("@FechaSalida", fechaSalida.Date));
                command.Parameters.Add(new SqlParameter("@CantidadPersonas", cantidadPersonas));
                command.Parameters.Add(new SqlParameter("@IncluirLavanderia", false));

                await using var reader = await command.ExecuteReaderAsync();

                if (!await reader.ReadAsync() || reader.IsDBNull(reader.GetOrdinal("Total")))
                {
                    throw new Exception("No fue posible calcular la tarifa del alojamiento seleccionado.");
                }

                var cantidadNoches = reader.GetInt32(reader.GetOrdinal("CantidadNoches"));
                var total = reader.GetDecimal(reader.GetOrdinal("Total"));
                var personasAdicionales = reader.GetInt32(reader.GetOrdinal("PersonasAdicionales"));
                var valorPersonasAdicionales = reader.GetDecimal(reader.GetOrdinal("ValorPersonasAdicionales"));

                return new ReservaDetalleCalculoViewModel
                {
                    AlojamientoId = alojamientoId,

                    PersonasAsignadas = cantidadPersonas,

                    PersonasAdicionales = personasAdicionales,

                    ValorPersonasAdicionales = valorPersonasAdicionales,

                    CantidadNoches = cantidadNoches,

                    Subtotal = total,

                    PrecioNoche = cantidadNoches > 0
                        ? total / cantidadNoches
                        : total
                };
            }
            finally
            {
                if (shouldClose)
                {
                    await connection.CloseAsync();
                }
            }
        }

        public async Task<decimal> ObtenerValorLavanderiaAsync(int sedeId)
        {
            return await _context.Tarifas
                .Where(t =>
                    t.SedeId == sedeId
                    && t.AlojamientoId == null
                    && t.Activo
                    && t.TipoTarifa.Nombre == "Servicio Adicional"
                )
                .Select(t => t.Precio)
                .FirstOrDefaultAsync();
        }

        public async Task CancelarAsync(Reserva reserva)
        {
            _context.Reservas.Update(reserva);
            await _context.SaveChangesAsync();
        }
    }
}
