using BibliotecaEscolarB.Model;

namespace BibliotecaEscolar.Repository.UsuarioRoleRepo.UsuarioRoleIRepo
{
    public interface IUsuarioRepo
    {
        Task<Usuario?> ValidarCredencialesAsinc(string email, string password);
        Usuario GetUsuario(int IdUsuario);
        ICollection<Usuario> GetUsuarios();
        bool CrearUsuario(Usuario usuario);
        bool ActualizarUsuario(Usuario usuario);
        bool ExisteUsuario(string gmail);
        bool ExisteUsuario(int idUsuario);
        bool DeshabilitarUsuario(int IdUsario);
        bool abilitarUsuario(int IdUsario);
        bool Guardar();
    }
}
