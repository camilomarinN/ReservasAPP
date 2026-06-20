using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservasApp.Models;
using ReservasApp.Services.Interfaces;

namespace ReservasApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TemporadaController : Controller
    {
        private readonly ITemporadaService _temporadaService;

        public TemporadaController(ITemporadaService temporadaService)
        {
            _temporadaService = temporadaService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? buscar,bool? temporadaAlta)
        {
            var temporadas =await _temporadaService.ObtenerTodasAsync();
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim().ToLower();
                temporadas = temporadas.Where(t => t.Nombre.ToLower().Contains(buscar)).ToList();
            }
            if (temporadaAlta.HasValue)
            {
                temporadas = temporadas
                    .Where(t => t.EsTemporadaAlta == temporadaAlta.Value).ToList();
            }
            ViewBag.Buscar = buscar;
            ViewBag.TemporadaAlta = temporadaAlta;

            return View(temporadas);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(
            Temporada temporada
        )
        {
            if (!ModelState.IsValid)
            {
                return View(temporada);
            }

            var existeCruce = await _temporadaService.ExisteCruceFechasAsync(temporada);
            if (existeCruce)
            {
                TempData["Error"] = "Ya existe una temporada activa en ese rango de fechas.";
                return View(temporada);
            }

            try
            {
                await _temporadaService.CrearAsync(temporada);
                TempData["Success"] = "Temporada creada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return View(temporada);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var temporada =
                await _temporadaService.ObtenerPorIdAsync(id);

            if (temporada == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(temporada);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            Temporada temporada
        )
        {
            if (!ModelState.IsValid)
            {
                return View(temporada);
            }

            var existeCruce = await _temporadaService.ExisteCruceFechasAsync(temporada);
            if (existeCruce)
            {
                TempData["Error"] = "Ya existe una temporada activa en ese rango de fechas.";

                return View(temporada);
            }

            try
            {
                await _temporadaService.ActualizarAsync(
                    temporada
                );

                TempData["Success"] =
                    "Temporada actualizada correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return View(temporada);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            try
            {
                var temporada = await _temporadaService.ObtenerPorIdAsync(id);

                if (temporada == null)
                {
                    return RedirectToAction(nameof(Index));
                }

                if (!temporada.Activo)
                {
                    var existeCruce = await _temporadaService.ExisteCruceFechasAsync(temporada);

                    if (existeCruce)
                    {
                        TempData["Error"] = "No se puede activar la temporada porque sus fechas se cruzan con otra temporada activa.";

                        return RedirectToAction(nameof(Index));
                    }
                }

                temporada.Activo = !temporada.Activo;

                await _temporadaService.ActualizarAsync(temporada);

                TempData["Success"] = temporada.Activo ? "Temporada activada." : "Temporada desactivada.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(nameof(Index));
            }
        }
    }
}