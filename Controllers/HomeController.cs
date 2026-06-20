using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservasApp.Services.Interfaces;

namespace ReservasApp.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ISedeService _sedeService;

        public HomeController(ISedeService sedeService)
        {
            _sedeService = sedeService;
        }

        public async Task<IActionResult> Index()
        {
            var sedes = await _sedeService.ObtenerTodasAsync();

            return View(sedes);
        }
    }
}
