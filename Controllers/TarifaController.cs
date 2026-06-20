using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using ReservasApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using ReservasApp.ViewModels;
using ReservasApp.Models;


namespace ReservasApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TarifaController : Controller
    {
        private readonly ITarifaService _tarifaService;
        private readonly ISedeService _sedeService;
        private readonly IAlojamientoService _alojamientoService;
        private readonly ITemporadaService _temporadaService;
        private readonly ITipoTarifaService _tipoTarifaService;

        public TarifaController(ITarifaService tarifaService,ISedeService sedeService,IAlojamientoService alojamientoService,ITemporadaService temporadaService,ITipoTarifaService tipoTarifaService)
        {
            _tarifaService = tarifaService;
            _sedeService = sedeService;
            _alojamientoService = alojamientoService;
            _temporadaService = temporadaService;
            _tipoTarifaService = tipoTarifaService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? buscar,
            int? tipoTarifaId,
            bool? especial,
            bool? activo,
            int pagina = 1
        )
        {
            const int registrosPorPagina = 10;

            var tarifas =
                await _tarifaService.ObtenerTodasAsync();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim().ToLower();

                tarifas = tarifas
                    .Where(t =>
                        t.Sede.Nombre.ToLower().Contains(buscar)
                        || (t.Alojamiento != null
                            && t.Alojamiento.Nombre.ToLower().Contains(buscar))
                        || t.TipoTarifa.Nombre.ToLower().Contains(buscar)
                    )
                    .ToList();
            }

            if (tipoTarifaId.HasValue)
            {
                tarifas = tarifas
                    .Where(t =>
                        t.TipoTarifaId == tipoTarifaId.Value
                    )
                    .ToList();
            }

            if (especial.HasValue)
            {
                tarifas = tarifas
                    .Where(t =>
                        t.EsTarifaEspecial == especial.Value
                    )
                    .ToList();
            }

            if (activo.HasValue)
            {
                tarifas = tarifas
                    .Where(t =>
                        t.Activo == activo.Value
                    )
                    .ToList();
            }

            var totalRegistros = tarifas.Count;

            var totalPaginas =
                (int)Math.Ceiling(
                    totalRegistros / (double)registrosPorPagina
                );

            tarifas = tarifas
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .ToList();

            await CargarCombosAsync();

            ViewBag.Buscar = buscar;
            ViewBag.TipoTarifaId = tipoTarifaId;
            ViewBag.Especial = especial;
            ViewBag.Activo = activo;

            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas;

            return View(tarifas);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarCombosAsync();

            return View(new Tarifa
            {
                Activo = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(TarifaFormViewModel vm)
        {
            if (!ModelState.IsValid) { await CargarCombosAsync(); return View(vm); }

            var tarifa = MapearDesdeViewModel(vm);
            var existe = await _tarifaService.ExisteTarifaDuplicadaAsync(tarifa);
            if (existe)
            {
                TempData["Error"] = "Ya existe una tarifa similar para este alojamiento, temporada y tipo.";
                await CargarCombosAsync();
                return View(vm);
            }
            try
            {
                tarifa.Activo = true;
                await _tarifaService.CrearAsync(tarifa);
                TempData["Success"] = "Tarifa creada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                await CargarCombosAsync();
                return View(vm);
            }
        }
        
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var tarifa = await _tarifaService.ObtenerPorIdAsync(id);
            if (tarifa == null) return RedirectToAction(nameof(Index));
            await CargarCombosAsync();
            return View(MapearAViewModel(tarifa));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(TarifaFormViewModel vm)
        {
            if (!ModelState.IsValid) { await CargarCombosAsync(); return View(vm); }

            var tarifa = MapearDesdeViewModel(vm);
            var existe = await _tarifaService.ExisteTarifaDuplicadaAsync(tarifa);
            if (existe)
            {
                TempData["Error"] = "Ya existe otra tarifa con esta misma configuración.";
                await CargarCombosAsync();
                return View(vm);
            }
            try
            {
                await _tarifaService.ActualizarAsync(tarifa);
                TempData["Success"] = "Tarifa actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                await CargarCombosAsync();
                return View(vm);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(
            int id
        )
        {
            var tarifa =
                await _tarifaService.ObtenerPorIdAsync(id);

            if (tarifa == null)
            {
                return RedirectToAction(nameof(Index));
            }

            tarifa.Activo = !tarifa.Activo;

            await _tarifaService.ActualizarAsync(
                tarifa
            );

            TempData["Success"] = tarifa.Activo ? "Tarifa activada." : "Tarifa desactivada.";

            return RedirectToAction(nameof(Index));
        }

        private static Tarifa MapearDesdeViewModel(TarifaFormViewModel vm) => new()
        {
            Id = vm.Id,
            SedeId = vm.SedeId,
            AlojamientoId = vm.AlojamientoId,
            TemporadaId = vm.TemporadaId,
            TipoTarifaId = vm.TipoTarifaId,
            CantidadPersonasMin = vm.CantidadPersonasMin,
            CantidadPersonasMax = vm.CantidadPersonasMax,
            Precio = vm.Precio,
            PrecioPersonaAdicional = vm.PrecioPersonaAdicional,
            EsTarifaEspecial = vm.EsTarifaEspecial,
            Activo = vm.Activo
        };

        private static TarifaFormViewModel MapearAViewModel(Tarifa t) => new()
        {
            Id = t.Id,
            SedeId = t.SedeId,
            AlojamientoId = t.AlojamientoId,
            TemporadaId = t.TemporadaId,
            TipoTarifaId = t.TipoTarifaId,
            CantidadPersonasMin = t.CantidadPersonasMin,
            CantidadPersonasMax = t.CantidadPersonasMax,
            Precio = t.Precio,
            PrecioPersonaAdicional = t.PrecioPersonaAdicional,
            EsTarifaEspecial = t.EsTarifaEspecial,
            Activo = t.Activo
        };

       private async Task CargarCombosAsync()
        {
            ViewBag.Sedes = new SelectList(
                await _sedeService.ObtenerTodasAsync(),
                "Id",
                "Nombre"
            );

            ViewBag.Alojamientos =
                await _alojamientoService.ObtenerTodosAsync();

            ViewBag.Temporadas = new SelectList(
                await _temporadaService.ObtenerTodasAsync(),
                "Id",
                "Nombre"
            );

            ViewBag.TiposTarifa = new SelectList(
                await _tipoTarifaService.ObtenerTodosAsync(),
                "Id",
                "Nombre"
            );
        }
    }
}