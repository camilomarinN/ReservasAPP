using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ReservasApp.Models;
using ReservasApp.Services.Interfaces;
using ReservasApp.ViewModels;

namespace ReservasApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AlojamientoController : Controller
    {
        private readonly IAlojamientoService _alojamientoService;
        private readonly ISedeService _sedeService;

        public AlojamientoController(IAlojamientoService alojamientoService, ISedeService sedeService)
        {
            _alojamientoService = alojamientoService;
            _sedeService = sedeService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? buscar, int? sedeId)
        {
            var alojamientos = await _alojamientoService.ObtenerTodosAsync();
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var b = buscar.Trim().ToLower();
                alojamientos = alojamientos.Where(a =>
                    a.Nombre.ToLower().Contains(b) ||
                    a.Sede.Nombre.ToLower().Contains(b)).ToList();
            }
            if (sedeId.HasValue)
                alojamientos = alojamientos.Where(a => a.SedeId == sedeId.Value).ToList();

            var sedes = await _sedeService.ObtenerTodasAsync();
            ViewBag.Buscar = buscar;
            ViewBag.SedeId = sedeId;
            ViewBag.Sedes = new SelectList(sedes, "Id", "Nombre", sedeId);
            return View(alojamientos);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarSedesAsync();
            return View(new AlojamientoFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(AlojamientoFormViewModel vm)
        {
            if (!ModelState.IsValid) { await CargarSedesAsync(vm.SedeId); return View(vm); }
            try
            {
                await _alojamientoService.CrearAsync(MapearDesdeViewModel(vm));
                TempData["Success"] = "Alojamiento creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                await CargarSedesAsync(vm.SedeId);
                return View(vm);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var alojamiento = await _alojamientoService.ObtenerPorIdAsync(id);
            if (alojamiento == null) return RedirectToAction(nameof(Index));
            await CargarSedesAsync(alojamiento.SedeId);
            return View(MapearAViewModel(alojamiento));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(AlojamientoFormViewModel vm)
        {
            if (!ModelState.IsValid) { await CargarSedesAsync(vm.SedeId); return View(vm); }
            try
            {
                await _alojamientoService.ActualizarAsync(MapearDesdeViewModel(vm));
                TempData["Success"] = "Alojamiento actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                await CargarSedesAsync(vm.SedeId);
                return View(vm);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            try
            {
                await _alojamientoService.CambiarEstadoAsync(id);
                TempData["Success"] = "Estado actualizado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task CargarSedesAsync(int? selectedId = null)
        {
            var sedes = await _sedeService.ObtenerTodasAsync();
            ViewBag.Sedes = new SelectList(sedes.Where(s => s.Activo), "Id", "Nombre", selectedId);
        }

        private static Alojamiento MapearDesdeViewModel(AlojamientoFormViewModel vm) => new()
        {
            Id = vm.Id,
            SedeId = vm.SedeId,
            Nombre = vm.Nombre,
            TipoAlojamiento = vm.TipoAlojamiento,
            CapacidadMaxima = vm.CapacidadMaxima,
            CapacidadVisitas = vm.CapacidadVisitas,
            CantidadHabitaciones = vm.CantidadHabitaciones,
            CantidadBanos = vm.CantidadBanos,
            TieneBano = vm.TieneBano,
            TieneCocina = vm.TieneCocina,
            TieneNevera = vm.TieneNevera,
            TieneTelevisor = vm.TieneTelevisor,
            TieneTerraza = vm.TieneTerraza,
            TieneParqueadero = vm.TieneParqueadero,
            Descripcion = vm.Descripcion,
            Activo = vm.Activo
        };

        private static AlojamientoFormViewModel MapearAViewModel(Alojamiento a) => new()
        {
            Id = a.Id,
            SedeId = a.SedeId,
            Nombre = a.Nombre,
            TipoAlojamiento = a.TipoAlojamiento,
            CapacidadMaxima = a.CapacidadMaxima,
            CapacidadVisitas = a.CapacidadVisitas,
            CantidadHabitaciones = a.CantidadHabitaciones,
            CantidadBanos = a.CantidadBanos,
            TieneBano = a.TieneBano,
            TieneCocina = a.TieneCocina,
            TieneNevera = a.TieneNevera,
            TieneTelevisor = a.TieneTelevisor,
            TieneTerraza = a.TieneTerraza,
            TieneParqueadero = a.TieneParqueadero,
            Descripcion = a.Descripcion,
            Activo = a.Activo
        };
    }
}