using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservasApp.Models;
using ReservasApp.Services.Interfaces;

namespace ReservasApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SedeController : Controller
    {
        private readonly ISedeService _sedeService;

        public SedeController(ISedeService sedeService)
        {
            _sedeService = sedeService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? buscar, string? tipo)
        {
            var sedes = await _sedeService.ObtenerTodasAsync();
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim().ToLower();
                sedes = sedes.Where(s => s.Nombre.ToLower().Contains(buscar)
                    || s.Ciudad.ToLower().Contains(buscar)).ToList();
            }
            if (!string.IsNullOrWhiteSpace(tipo))
                sedes = sedes.Where(s => s.Tipo == tipo).ToList();

            ViewBag.Buscar = buscar;
            ViewBag.Tipo = tipo;
            return View(sedes);
        }

        [HttpGet]
        public IActionResult Crear() => View(new Sede { Nombre = "", Ciudad = "", Tipo = "" });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Sede sede)
        {
            if (!ModelState.IsValid) return View(sede);
            try
            {
                await _sedeService.CrearAsync(sede);
                TempData["Success"] = "Sede creada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View(sede);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var sede = await _sedeService.ObtenerPorIdAsync(id);
            if (sede == null) return RedirectToAction(nameof(Index));
            return View(sede);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Sede sede)
        {
            if (!ModelState.IsValid) return View(sede);
            try
            {
                await _sedeService.ActualizarAsync(sede);
                TempData["Success"] = "Sede actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View(sede);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            try
            {
                await _sedeService.CambiarEstadoAsync(id);
                TempData["Success"] = "Estado actualizado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}