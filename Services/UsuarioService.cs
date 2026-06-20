using ReservasApp.Repositories.Interfaces;
using ReservasApp.Services.Interfaces;
using ReservasApp.Models;

namespace ReservasApp.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<List<Usuario>> ObtenerTodosAsync()
        {
            return await _usuarioRepository.ObtenerTodosAsync();
        }

        public async Task<Usuario?> ObtenerPorIdAsync(int id)
        {
            return await _usuarioRepository.ObtenerPorIdAsync(id);
        }

        public async Task CrearAsync(Usuario usuario)
        {
            var usuarioExistente = await _usuarioRepository
                .ObtenerPorCorreoAsync(usuario.Correo);

            if (usuarioExistente != null)
            {
                throw new Exception("El correo ya está registrado.");
            }

            usuario.FechaRegistro = DateTime.Now;

            usuario.Activo = true;

            await _usuarioRepository.CrearAsync(usuario);
        }

        public async Task ActualizarAsync(Usuario usuario)
        {
            var usuarioExistente = await _usuarioRepository
                .ObtenerPorIdAsync(usuario.Id);

            if (usuarioExistente == null)
            {
                throw new Exception("Usuario no encontrado.");
            }

            usuarioExistente.Nombres = usuario.Nombres;
            usuarioExistente.Apellidos = usuario.Apellidos;
            usuarioExistente.Documento = usuario.Documento;
            usuarioExistente.Correo = usuario.Correo;
            usuarioExistente.Telefono = usuario.Telefono;

            await _usuarioRepository.ActualizarAsync(usuarioExistente);
        }

        public async Task EliminarAsync(int id)
        {
            var usuarioExistente = await _usuarioRepository
                .ObtenerPorIdAsync(id);

            if (usuarioExistente == null)
            {
                throw new Exception("El usuario no existe.");
            }

            await _usuarioRepository.EliminarAsync(id);
        }

        public async Task<Usuario?> ObtenerPorCorreoAsync(string correo)
        {
            return await _usuarioRepository.ObtenerPorCorreoAsync(correo);
        }

        public async Task<Rol?> ObtenerRolPorNombreAsync(string nombre)
        {
            return await _usuarioRepository.ObtenerRolPorNombreAsync(nombre);
        }
    }
}