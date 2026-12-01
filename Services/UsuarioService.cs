using VetCarePro.DAO;
using VetCarePro.Models;
using VetCarePro.Repository;

namespace VetCarePro.Services
{
    public class UsuarioService
    {
        IUsuario _usuario;
        public UsuarioService(IUsuario usuario)
        {
            _usuario = usuario;
        }

        public Usuario Login(string email, string password)
        {
            //buscar
            Usuario usuario = _usuario.BuscarPorEmail(email);

            //ver si existe
            if (usuario == null)
            {
                return null;
            }
            // Compatibilidad temporal con cuentas antiguas en texto plano y migración al iniciar sesión.
            string almacenada = usuario.password ?? string.Empty;
            bool esHash = almacenada.StartsWith("$2", StringComparison.Ordinal);
            bool ok;
            try { ok = esHash ? BCrypt.Net.BCrypt.Verify(password, almacenada) : almacenada == password; }
            catch { ok = false; }
            if (!ok) return null;
            if (!esHash)
            {
                string nuevoHash = BCrypt.Net.BCrypt.HashPassword(password);
                _usuario.ActualizarPasswordHash(usuario.idusuario, nuevoHash);
                usuario.password = nuevoHash;
            }
            return usuario;
        }
    }
}
