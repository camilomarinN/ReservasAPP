using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ReservasApp.Models;
using ReservasApp.Services.Interfaces;
using ReservasApp.ViewModels;
using System.Security.Claims;


namespace ReservasApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly PasswordHasher<Usuario> _passwordHasher;
        private readonly IAuthService _authService;

        public AuthController(IUsuarioService usuarioService, IAuthService authService)
        {
            _usuarioService = usuarioService;
            _authService = authService;
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            try
            {
                var rolUsuario = await _usuarioService.ObtenerRolPorNombreAsync("Usuario");

                if (rolUsuario == null)
                {
                    TempData["Error"] = "No existe el rol Usuario configurado.";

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
                    RolId = rolUsuario.Id,
                    PasswordHash = string.Empty
                };

                usuario.PasswordHash = _passwordHasher
                    .HashPassword(usuario, model.Password);

                await _usuarioService.CrearAsync(usuario);

                TempData["Mensaje"] =
                    "Usuario registrado correctamente.";

                return RedirectToAction(nameof(Login));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = await _usuarioService
                .ObtenerPorCorreoAsync(model.Correo);

            if (usuario == null)
            {
                TempData["Error"] = "Usuario no encontrado.";
                return View(model);
            }

            if (!usuario.Activo)
            {
                TempData["Error"] =
                    "Tu usuario se encuentra desactivado.";

                return View(model);
            }

            var resultado = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.PasswordHash,
                model.Password
            );

            if (resultado == PasswordVerificationResult.Failed)
            {
                TempData["Error"] = "Contraseña incorrecta.";

                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),

                new Claim(ClaimTypes.Name, usuario.Correo),

                new Claim("NombreCompleto", $"{usuario.Nombres} {usuario.Apellidos}"),
                new Claim(ClaimTypes.Role, usuario.Rol.Nombre)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _authService.SolicitarResetPasswordAsync(model.Correo);
            TempData["Mensaje"] = "Si el correo existe, recibirás instrucciones.";

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
                return BadRequest("Token vacío");

            var usuario = await _authService.ValidarTokenResetAsync(token);

            if (usuario == null)
            {
                TempData["Error"] = "El enlace de recuperación es inválido o ha expirado.";
                return RedirectToAction("Login");
            }

            var model = new ResetPasswordViewModel
            {
                Token = token
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var resultado = await _authService
                .CambiarPasswordAsync(model.Token, model.NuevaPassword);

            if (!resultado)
            {
                TempData["Error"] = "Token inválido o expirado";
                return View(model);
            }

            TempData["Mensaje"] = "Contraseña actualizada correctamente";
            return RedirectToAction("Login");
        }
    }
}
