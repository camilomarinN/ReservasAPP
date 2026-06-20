using ReservasApp.Models;

namespace ReservasApp.Services.Interfaces
{
    public interface IUsuarioService
    {
        Task<List<Usuario>> ObtenerTodosAsync();

        Task<Usuario?> ObtenerPorIdAsync(int id);

        Task CrearAsync(Usuario usuario);

        Task ActualizarAsync(Usuario usuario);

        Task EliminarAsync(int id);

        Task<Usuario?> ObtenerPorCorreoAsync(string correo);
        
        Task<Rol?> ObtenerRolPorNombreAsync(string nombre);

        
    }
}