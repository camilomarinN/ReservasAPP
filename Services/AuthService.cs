using ReservasApp.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using ReservasApp.Models;
using ReservasApp.Data;
using System.Text;

namespace ReservasApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(AppDbContext context, IEmailService emailService, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _emailService = emailService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task SolicitarResetPasswordAsync(string correo)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == correo && u.Activo);

            if (usuario == null)
                return;

            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

            var tokenHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(token))
            );

            var expiracion = DateTime.Now.AddHours(1);

            var tokensAntiguos = await _context.PasswordResetTokens
                .Where(t => t.UsuarioId == usuario.Id && !t.Usado)
                .ToListAsync();

            foreach (var t in tokensAntiguos)
            {
                t.Usado = true;
            }

            var resetToken = new PasswordResetToken
            {
                UsuarioId = usuario.Id,
                TokenHash = tokenHash,
                FechaExpiracion = expiracion,
                FechaCreacion = DateTime.Now,
                Usado = false
            };

            _context.PasswordResetTokens.Add(resetToken);

            await _context.SaveChangesAsync();

            var request = _httpContextAccessor.HttpContext?.Request;

            if (request == null)
                throw new Exception("Request no disponible.");

            var baseUrl = $"{request.Scheme}://{request.Host}";

            var encodedToken = Uri.EscapeDataString(token);

            var resetLink = $"{baseUrl}/Auth/ResetPassword?token={encodedToken}";

            var emailHtml = $@"
            <h2>Recuperación de contraseña</h2>
            <p>Hemos recibido una solicitud para restablecer tu contraseña.</p>

            <p>
                Haz clic en el siguiente enlace para continuar:
            </p>

            <a href='{resetLink}' 
            style='display:inline-block;padding:10px 20px;background:#dc3545;color:#fff;text-decoration:none;border-radius:5px;'>
            Restablecer contraseña
            </a>

            <p>Este enlace expirará en 1 hora.</p>
            ";

            await _emailService.SendEmailAsync(
                usuario.Correo,
                "Recuperación de contraseña",
                emailHtml
            );
        }

        public async Task<Usuario?> ValidarTokenResetAsync(string token)
        {
            var tokenHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(token))
            );

            var resetToken = await _context.PasswordResetTokens
                .Include(t => t.Usuario)
                .FirstOrDefaultAsync(t =>
                    t.TokenHash == tokenHash &&
                    !t.Usado);

            if (resetToken == null)
                return null;

            if (resetToken.FechaExpiracion < DateTime.Now)
                return null;

            return resetToken.Usuario;
        }

        public async Task<bool> CambiarPasswordAsync(string token, string nuevaPassword)
        {
            var tokenHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(token))
            );

            var resetToken = await _context.PasswordResetTokens
                .Include(t => t.Usuario)
                .FirstOrDefaultAsync(t =>
                    t.TokenHash == tokenHash &&
                    !t.Usado);

            if (resetToken == null)
                return false;

            if (resetToken.FechaExpiracion < DateTime.Now)
                return false;

            var usuario = resetToken.Usuario;

            usuario.PasswordHash = new PasswordHasher<Usuario>()
                .HashPassword(usuario, nuevaPassword);

            resetToken.Usado = true;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}