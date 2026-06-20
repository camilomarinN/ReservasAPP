using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ReservasApp.Models;
using ReservasApp.Models.ViewModels.Usuarios;
using ReservasApp.Services.Interfaces;

namespace ReservasApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsuarioController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly PasswordHasher<Usuario> _passwordHasher;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? busqueda)
        {
            var usuarios = await _usuarioService.ObtenerTodosAsync();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                busqueda = busqueda.ToLower();

                usuarios = usuarios.Where(u =>
                    u.Nombres.ToLower().Contains(busqueda) ||
                    u.Documento.ToLower().Contains(busqueda) ||
                    u.Id.ToString().Contains(busqueda)
                ).ToList();
            }

            ViewBag.Busqueda = busqueda;

            return View("UserManagement", usuarios);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(CrearUsuarioViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var usuarioExistente = await _usuarioService
                    .ObtenerPorCorreoAsync(model.Correo);

                if (usuarioExistente != null)
                {
                    TempData["Error"] = "El correo ya está registrado.";
                    return View(model);
                }

                var usuario = new Usuario
                {
                    Nombres = model.Nombres,
                    Apellidos = model.Apellidos,
                    Documento = model.Documento,
                    Correo = model.Correo,
                    Telefono = model.Telefono,
                    FechaRegistro = DateTime.Now,
                    Activo = true,
                    PasswordHash = string.Empty
                };

                usuario.PasswordHash = _passwordHasher
                    .HashPassword(usuario, model.Password);

                await _usuarioService.CrearAsync(usuario);

                TempData["Success"] = "Usuario creado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var usuario = await _usuarioService.ObtenerPorIdAsync(id);

            if (usuario == null)
            {
                TempData["Error"] = "Usuario no encontrado.";
                return RedirectToAction(nameof(Index));
            }

            if (!usuario.Activo)
            {
                TempData["Error"] =
                    "No puedes editar un usuario desactivado.";

                return RedirectToAction(nameof(Index));
            }

            var model = new EditarUsuarioViewModel
            {
                Id = usuario.Id,
                Nombres = usuario.Nombres,
                Apellidos = usuario.Apellidos,
                Documento = usuario.Documento,
                Correo = usuario.Correo,
                Telefono = usuario.Telefono,
                Activo = usuario.Activo
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(EditarUsuarioViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var usuario = await _usuarioService
                    .ObtenerPorIdAsync(model.Id);

                if (usuario == null)
                {
                    TempData["Error"] = "Usuario no encontrado.";

                    return RedirectToAction(nameof(Index));
                }

                if (!usuario.Activo)
                {
                    TempData["Error"] =
                        "No puedes editar un usuario desactivado.";

                    return RedirectToAction(nameof(Index));
                }

                var usuarioConCorreo = await _usuarioService
                    .ObtenerPorCorreoAsync(model.Correo);

                if (
                    usuarioConCorreo != null &&
                    usuarioConCorreo.Id != model.Id
                )
                {
                    TempData["Error"] =
                        "El correo ya pertenece a otro usuario.";

                    return View(model);
                }
                if (usuario.Correo == User.Identity?.Name && !model.Activo)
                {
                    TempData["Error"] = "No puedes desactivar tu propio usuario.";
                    return View(model);
                }

                usuario.Nombres = model.Nombres;
                usuario.Apellidos = model.Apellidos;
                usuario.Documento = model.Documento;
                usuario.Correo = model.Correo;
                usuario.Telefono = model.Telefono;
                usuario.Activo = model.Activo;

                await _usuarioService.ActualizarAsync(usuario);

                TempData["Success"] =
                    "Usuario actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var usuario = await _usuarioService.ObtenerPorIdAsync(id);

                if (usuario == null)
                {
                    TempData["Error"] = "Usuario no encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                if (usuario.Correo == User.Identity?.Name)
                {
                    TempData["Error"] =
                        "No puedes desactivar tu propio usuario.";

                    return RedirectToAction(nameof(Index));
                }

                usuario.Activo = false;

                await _usuarioService.ActualizarAsync(usuario);

                TempData["Success"] =
                    "Usuario desactivado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activar(int id)
        {
            try
            {
                var usuario = await _usuarioService.ObtenerPorIdAsync(id);

                if (usuario == null)
                {
                    TempData["Error"] = "Usuario no encontrado.";

                    return RedirectToAction(nameof(Index));
                }

                usuario.Activo = true;

                await _usuarioService.ActualizarAsync(usuario);

                TempData["Success"] =
                    "Usuario activado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}