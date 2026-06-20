using ReservasApp.Models;
using ReservasApp.Repositories.Interfaces;
using ReservasApp.Services.Interfaces;
using ReservasApp.ViewModels;

namespace ReservasApp.Services
{
    public class ReservaService : IReservaService
    {
        private readonly IReservaRepository _reservaRepository;

        public ReservaService(IReservaRepository reservaRepository)
        {
            _reservaRepository = reservaRepository;
        }

        public async Task<Reserva?> ObtenerPorIdAsync(int id)
        {
            return await _reservaRepository.ObtenerPorIdAsync(id);
        }

        public async Task<List<Reserva>> ObtenerPorUsuarioAsync(int usuarioId)
        {
            return await _reservaRepository.ObtenerPorUsuarioAsync(usuarioId);
        }

        public async Task<List<Reserva>> ObtenerTodasAsync()
        {
            return await _reservaRepository.ObtenerTodasAsync();
        }

        public async Task CrearAsync(Reserva reserva)
        {
            ValidarReserva(reserva);

            foreach (var detalle in reserva.ReservaAlojamientos)
            {
                var disponible = await _reservaRepository.EstaAlojamientoDisponibleAsync(
                    detalle.AlojamientoId,
                    reserva.FechaIngreso,
                    reserva.FechaSalida
                );

                if (!disponible)
                {
                    throw new Exception("Uno de los alojamientos seleccionados no está disponible.");
                }
            }

            reserva.FechaReserva = DateTime.Now;

            await _reservaRepository.CrearAsync(reserva);
        }

        public async Task ActualizarAsync(Reserva reserva)
        {
            ValidarReserva(reserva);
            await _reservaRepository.ActualizarAsync(reserva);
        }

        public async Task<bool> EstaAlojamientoDisponibleAsync(
            int alojamientoId,
            DateTime fechaIngreso,
            DateTime fechaSalida,
            int? reservaIdExcluida = null
        )
        {
            if (fechaSalida <= fechaIngreso)
            {
                throw new Exception("La fecha de salida debe ser mayor a la fecha de ingreso.");
            }

            return await _reservaRepository.EstaAlojamientoDisponibleAsync(
                alojamientoId,
                fechaIngreso,
                fechaSalida,
                reservaIdExcluida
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
            if (fechaSalida <= fechaIngreso)
            {
                throw new Exception("La fecha de salida debe ser mayor a la fecha de ingreso.");
            }

            if (cantidadPersonas.HasValue && cantidadPersonas.Value <= 0)
            {
                throw new Exception("La cantidad de personas debe ser mayor a cero.");
            }

            if (cantidadHabitaciones.HasValue && cantidadHabitaciones.Value <= 0)
            {
                throw new Exception("La cantidad de habitaciones debe ser mayor a cero.");
            }

            return await _reservaRepository.ConsultarDisponibilidadAsync(
                fechaIngreso,
                fechaSalida,
                sedeId,
                cantidadPersonas,
                cantidadHabitaciones
            );
        }

        public async Task<ReservaConfirmacionViewModel> PrepararReservaAsync(ReservaSeleccionViewModel seleccion)
        {
            ValidarSeleccion(seleccion);

            var fechaIngreso = seleccion.FechaIngreso!.Value.Date;
            var fechaSalida = seleccion.FechaSalida!.Value.Date;
            var cantidadPersonas = seleccion.PersonasReserva!.Value;
            var alojamientoIds = seleccion.AlojamientoIds.Distinct().ToList();
            var alojamientos = await _reservaRepository.ObtenerAlojamientosPorIdsAsync(alojamientoIds);

            if (alojamientos.Count != alojamientoIds.Count)
            {
                throw new Exception("Uno o varios alojamientos seleccionados no existen o no están activos.");
            }

            if (alojamientos.Select(a => a.SedeId).Distinct().Count() > 1)
            {
                throw new Exception("Los alojamientos seleccionados deben pertenecer a la misma sede.");
            }

            if (alojamientos.Sum(a => a.CapacidadMaxima + a.CapacidadVisitas) < cantidadPersonas)
            {
                throw new Exception("La capacidad de los alojamientos seleccionados no cubre la cantidad de personas.");
            }

            foreach (var alojamiento in alojamientos)
            {
                var disponible = await _reservaRepository.EstaAlojamientoDisponibleAsync(
                    alojamiento.Id,
                    fechaIngreso,
                    fechaSalida
                );

                if (!disponible)
                {
                    throw new Exception($"El alojamiento {alojamiento.Nombre} ya no está disponible para las fechas seleccionadas.");
                }
            }

            var personasPorAlojamiento = DistribuirPersonas(alojamientos, cantidadPersonas);
            var detalles = new List<ReservaDetalleCalculoViewModel>();

            foreach (var alojamiento in alojamientos.OrderByDescending(a => a.CapacidadMaxima))
            {
                var detalle = await _reservaRepository.CalcularTarifaAsync(
                    alojamiento.Id,
                    fechaIngreso,
                    fechaSalida,
                    personasPorAlojamiento[alojamiento.Id]
                );

                detalle.Sede = alojamiento.Sede.Nombre;
                detalle.Alojamiento = alojamiento.Nombre;
                detalle.CapacidadMaxima = alojamiento.CapacidadMaxima;

                detalles.Add(detalle);
            }

            var valorLavanderia = seleccion.IncluyeLavanderia
                ? await _reservaRepository.ObtenerValorLavanderiaAsync(alojamientos.First().SedeId)
                : 0;

            return new ReservaConfirmacionViewModel
            {
                Seleccion = seleccion,
                Detalles = detalles,
                ValorLavanderia = valorLavanderia
            };
        }

        public async Task<int> CrearDesdeSeleccionAsync(int usuarioId, ReservaSeleccionViewModel seleccion)
        {
            var confirmacion = await PrepararReservaAsync(seleccion);
            var estadoPendienteId = await _reservaRepository.ObtenerEstadoReservaIdAsync("Pendiente");

            var reserva = new Reserva
            {
                UsuarioId = usuarioId,
                EstadoReservaId = estadoPendienteId,
                FechaReserva = DateTime.Now,
                FechaIngreso = seleccion.FechaIngreso!.Value.Date,
                FechaSalida = seleccion.FechaSalida!.Value.Date,
                CantidadPersonas = seleccion.PersonasReserva!.Value,
                CantidadHabitaciones = confirmacion.Detalles.Count,
                IncluyeLavanderia = seleccion.IncluyeLavanderia,
                Total = confirmacion.Total,
                Observaciones = seleccion.Observaciones
            };

            foreach (var detalle in confirmacion.Detalles)
            {
                reserva.ReservaAlojamientos.Add(new ReservaAlojamiento
                {
                    AlojamientoId = detalle.AlojamientoId,
                    PrecioNoche = detalle.PrecioNoche,
                    CantidadNoches = detalle.CantidadNoches,
                    Subtotal = detalle.Subtotal
                });
            }

            await CrearAsync(reserva);

            return reserva.Id;
        }

        private static void ValidarReserva(Reserva reserva)
        {
            if (reserva.FechaSalida <= reserva.FechaIngreso)
            {
                throw new Exception("La fecha de salida debe ser mayor a la fecha de ingreso.");
            }

            if (reserva.CantidadPersonas <= 0)
            {
                throw new Exception("La cantidad de personas debe ser mayor a cero.");
            }

            if (reserva.CantidadHabitaciones <= 0)
            {
                throw new Exception("La cantidad de habitaciones debe ser mayor a cero.");
            }

            if (!reserva.ReservaAlojamientos.Any())
            {
                throw new Exception("Debe seleccionar al menos un alojamiento.");
            }
        }

        private static void ValidarSeleccion(ReservaSeleccionViewModel seleccion)
        {
            if (!seleccion.FechaIngreso.HasValue || !seleccion.FechaSalida.HasValue)
            {
                throw new Exception("Las fechas son obligatorias.");
            }

            if (seleccion.FechaSalida.Value.Date <= seleccion.FechaIngreso.Value.Date)
            {
                throw new Exception("La fecha de salida debe ser mayor a la fecha de ingreso.");
            }

            if (!seleccion.PersonasReserva.HasValue || seleccion.PersonasReserva.Value <= 0)
            {
                throw new Exception("La cantidad de personas es obligatoria para reservar.");
            }

            if (!seleccion.AlojamientoIds.Any())
            {
                throw new Exception("Debe seleccionar al menos un alojamiento.");
            }

            if (seleccion.CantidadHabitaciones.HasValue
                && seleccion.AlojamientoIds.Distinct().Count() != seleccion.CantidadHabitaciones.Value)
            {
                throw new Exception("Debe seleccionar exactamente la cantidad de alojamientos solicitada.");
            }

            if (seleccion.PersonasReserva.Value < seleccion.AlojamientoIds.Distinct().Count())
            {
                throw new Exception("La cantidad de personas no puede ser menor a los alojamientos seleccionados.");
            }
        }

        private static Dictionary<int, int> DistribuirPersonas(
            List<Alojamiento> alojamientos,
            int cantidadPersonas
        )
        {
            var ordenados = alojamientos.OrderByDescending(a => a.CapacidadMaxima).ToList();

            var distribucion = ordenados.ToDictionary(a => a.Id, _ => 0);

            var pendientes = cantidadPersonas;
            foreach (var alojamiento in ordenados)
            {
                if (pendientes <= 0)
                {
                    break;
                }

                var asignadas = Math.Min(alojamiento.CapacidadMaxima,pendientes);
                distribucion[alojamiento.Id] = asignadas;
                pendientes -= asignadas;
            }
            if (pendientes > 0)
            {
                foreach (var alojamiento in ordenados)
                {
                    if (pendientes <= 0)
                    {
                        break;
                    }

                    var cuposVisita =
                        alojamiento.CapacidadVisitas;

                    var adicionales = Math.Min(
                        cuposVisita,
                        pendientes
                    );

                    distribucion[alojamiento.Id] += adicionales;

                    pendientes -= adicionales;
                }
            }

            if (pendientes > 0)
            {
                throw new Exception(
                    "La capacidad de los alojamientos seleccionados no cubre la cantidad de personas."
                );
            }

            return distribucion;
        }

        public async Task CancelarAsync(int reservaId, int usuarioId)
        {
            var reserva = await _reservaRepository.ObtenerPorIdAsync(reservaId);

            if (reserva == null)
            {
                throw new Exception("La reserva no existe.");
            }

            if (reserva.UsuarioId != usuarioId)
            {
                throw new Exception("No tienes permisos para cancelar esta reserva.");
            }

            if (reserva.EstadoReserva.Nombre == "Cancelada")
            {
                throw new Exception("La reserva ya fue cancelada.");
            }

            reserva.EstadoReservaId =
                await _reservaRepository.ObtenerEstadoReservaIdAsync("Cancelada");

            await _reservaRepository.CancelarAsync(reserva);
        }
    }
}
