using ReservasApp.Models;

namespace ReservasApp.Services.Interfaces
{
    public interface IAuthService
    {
        Task SolicitarResetPasswordAsync(string correo);

        Task<Usuario?> ValidarTokenResetAsync(string token);

        Task<bool> CambiarPasswordAsync(string token, string nuevaPassword);
    }
}