using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservasApp.Services.Interfaces;
using ReservasApp.ViewModels;
using System.Security.Claims;

namespace ReservasApp.Controllers
{
    [Authorize]
    public class ReservaController : Controller
    {
        private readonly ISedeService _sedeService;
        private readonly IReservaService _reservaService;
        private readonly IUsuarioService _usuarioService;

        public ReservaController(
            ISedeService sedeService,
            IReservaService reservaService,
            IUsuarioService usuarioService
        )
        {
            _sedeService = sedeService;
            _reservaService = reservaService;
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public async Task<IActionResult> Fechas(int id)
        {
            var sede = await _sedeService.ObtenerPorIdAsync(id);

            if (sede == null)
            {
                return NotFound();
            }

            var model = new ReservaConsultaViewModel
            {
                SedeId = sede.Id,
                NombreSede = sede.Nombre,
                FechaIngreso = DateTime.Today,
                FechaSalida = DateTime.Today.AddDays(1),
                CantidadPersonas = null,
                CantidadHabitaciones = null
            };  

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Fechas(ReservaConsultaViewModel model)
        {
            var sede = await _sedeService.ObtenerPorIdAsync(model.SedeId);

            if (sede == null)
            {
                return NotFound();
            }

            model.NombreSede = sede.Nombre;

            if (model.FechaIngreso.HasValue
                && model.FechaSalida.HasValue
                && model.FechaSalida.Value.Date <= model.FechaIngreso.Value.Date)
            {
                ModelState.AddModelError(
                    nameof(model.FechaSalida),
                    "La fecha de salida debe ser mayor a la fecha de ingreso."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var alojamientos = await _reservaService.ConsultarDisponibilidadAsync(
                model.FechaIngreso!.Value,
                model.FechaSalida!.Value,
                model.SedeId,
                model.CantidadPersonas,
                model.CantidadHabitaciones
            );

            var disponibilidad = new ReservaDisponibilidadViewModel
            {
                Consulta = model,
                Alojamientos = alojamientos
            };

            return View("Disponibilidad", disponibilidad);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirmar(ReservaSeleccionViewModel seleccion)
        {
            try
            {
                var confirmacion = await _reservaService.PrepararReservaAsync(seleccion);

                return View(confirmacion);
            }
            catch (Exception ex)
            {
                var disponibilidad = await ReconstruirDisponibilidadAsync(
                    seleccion,
                    ex.Message
                );

                return View("Disponibilidad", disponibilidad);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(ReservaSeleccionViewModel seleccion)
        {
            try
            {
                var usuarioId = await ObtenerUsuarioIdAsync();

                var reservaId = await _reservaService.CrearDesdeSeleccionAsync(
                    usuarioId,
                    seleccion
                );

                TempData["Mensaje"] =
                    $"Reserva #{reservaId} creada correctamente.";

                return RedirectToAction(nameof(MisAlojamientos));
            }
            catch (Exception ex)
            {
                var disponibilidad = await ReconstruirDisponibilidadAsync(
                    seleccion,
                    ex.Message
                );

                return View("Disponibilidad", disponibilidad);
            }
        }

        [HttpGet]
        public async Task<IActionResult> MisAlojamientos()
        {
            var usuarioId = await ObtenerUsuarioIdAsync();

            var reservas = await _reservaService.ObtenerPorUsuarioAsync(
                usuarioId
            );

            return View(new MisReservasViewModel
            {
                Reservas = reservas
            });
        }

        private async Task<ReservaDisponibilidadViewModel> ReconstruirDisponibilidadAsync(
            ReservaSeleccionViewModel seleccion,
            string mensajeError
        )
        {
            var sede = await _sedeService.ObtenerPorIdAsync(
                seleccion.SedeId
            );

            var consulta = new ReservaConsultaViewModel
            {
                SedeId = seleccion.SedeId,
                NombreSede = sede?.Nombre ?? seleccion.NombreSede,
                FechaIngreso = seleccion.FechaIngreso,
                FechaSalida = seleccion.FechaSalida,
                CantidadHabitaciones = seleccion.CantidadHabitaciones
            };

            var alojamientos = new List<DisponibilidadAlojamientoViewModel>();

            if (
                consulta.FechaIngreso.HasValue
                && consulta.FechaSalida.HasValue
            )
            {
                alojamientos = await _reservaService.ConsultarDisponibilidadAsync(
                    consulta.FechaIngreso.Value,
                    consulta.FechaSalida.Value,
                    consulta.SedeId,
                    null,
                    consulta.CantidadHabitaciones
                );
            }

            return new ReservaDisponibilidadViewModel
            {
                Consulta = consulta,
                Alojamientos = alojamientos,
                MensajeError = mensajeError
            };
        }

        private async Task<int> ObtenerUsuarioIdAsync()
        {
            var idClaim = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (int.TryParse(idClaim, out var usuarioId))
            {
                return usuarioId;
            }

            var correo = User.Identity?.Name;

            if (!string.IsNullOrWhiteSpace(correo))
            {
                var usuario = await _usuarioService.ObtenerPorCorreoAsync(
                    correo
                );

                if (usuario != null)
                {
                    return usuario.Id;
                }
            }

            throw new Exception(
                "No fue posible identificar el usuario autenticado. Cierra sesión e ingresa de nuevo."
            );
        }

        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            var usuarioId = await ObtenerUsuarioIdAsync();

            var reserva = await _reservaService.ObtenerPorIdAsync(id);

            if (reserva == null || reserva.UsuarioId != usuarioId)
            {
                return NotFound();
            }

            var model = new ReservaDetalleViewModel
            {
                Reserva = reserva,
                Sede = reserva.ReservaAlojamientos
                    .FirstOrDefault()?.Alojamiento.Sede.Nombre ?? "Sin sede",

                Alojamientos = reserva.ReservaAlojamientos
                    .Select(ra => ra.Alojamiento.Nombre)
                    .ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id)
        {
            try
            {
                var usuarioId = await ObtenerUsuarioIdAsync();

                await _reservaService.CancelarAsync(id, usuarioId);

                TempData["Mensaje"] =
                    $"La reserva #{id} fue cancelada correctamente.";
            }
            catch (Exception ex)
            {
                TempData["MensajeError"] = ex.Message;
            }

            return RedirectToAction(nameof(MisAlojamientos));
        }
    }
}