using BibliotecaEscolarB.Model;

namespace BibliotecaEscolar.Repository.JwtRepository
{
    public interface IJwtRepository
    {
        string GenerateToken(Usuario usuario);
    }
}
