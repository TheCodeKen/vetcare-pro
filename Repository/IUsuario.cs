using VetCarePro.Models;

namespace VetCarePro.Repository
{
    public interface IUsuario:ICrud<Usuario>, IConsulta<Usuario>
    {
        int InsertarUsuario(Usuario objeto);
        Usuario BuscarPorEmail(string email);
        void ActualizarPasswordHash(int idUsuario, string passwordHash);



    }
}
