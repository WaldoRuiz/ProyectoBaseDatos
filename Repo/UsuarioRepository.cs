using BibliotecaEscolar.Repository.UsuarioRoleRepo.UsuarioRoleIRepo;
using BibliotecaEscolarB.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaEscolar.Repository.UsuarioRoleRepo
{
    public class UsuarioRepository : IUsuarioRepo
    {
        private readonly ModelContext _context;
        private readonly PasswordHasher<Usuario> _hasher = new PasswordHasher<Usuario>();
        public UsuarioRepository(ModelContext context)
        {
            _context = context;
        }

        public bool abilitarUsuario(int IdUsario)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.IdUsuario == IdUsario);
            if (usuario != null)
            {
                usuario.Activo = true;
                _context.Update(usuario);
                return Guardar();
            }
            return false;
        }

        public bool ActualizarUsuario(Usuario usuario)
        {
            try
            {
      
                var usuarioExistente = _context.Usuarios
                    .FirstOrDefault(u => u.IdUsuario == usuario.IdUsuario);

                if (usuarioExistente == null)
                    return false;

                usuarioExistente.Nombre = usuario.Nombre;
                usuarioExistente.Apellido = usuario.Apellido;
                usuarioExistente.Email = usuario.Email;
                usuarioExistente.RolId = usuario.RolId;
                usuarioExistente.Activo = usuario.Activo;

                if (!string.IsNullOrEmpty(usuario.Password))
                {
                    usuarioExistente.Password = _hasher.HashPassword(usuario, usuario.Password);
                }

                return Guardar();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar usuario: {ex.Message}");
                return false;
            }
        }

        public bool CrearUsuario(Usuario usuario)
        {
            usuario.Password = _hasher.HashPassword(usuario, usuario.Password);
            _context.Add(usuario);
            return Guardar();
        }

        public bool DeshabilitarUsuario(int IdUsario)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.IdUsuario == IdUsario);
            if (usuario != null)
            {
                usuario.Activo = false;
                _context.Update(usuario);
                return Guardar();
            }
            return false;
        }

        public bool ExisteUsuario(string gmail)
        {
            return _context.Usuarios.Count(u => u.Email == gmail) > 0;

        }

        public bool ExisteUsuario(int idUsuario)
        {
            return _context.Usuarios.Count(u => u.IdUsuario == idUsuario) >0;

        }

        public Usuario GetUsuario(int IdUsuario)
        {
            var usuario = _context.Usuarios.Include(u => u.Rol).FirstOrDefault(u => u.IdUsuario == IdUsuario);
            return usuario!;
        }

        public ICollection<Usuario> GetUsuarios()
        {
            return _context.Usuarios.Include(u => u.Rol).ToList();
        }

        public bool Guardar()
        {
            return _context.SaveChanges() >= 0;
        }

        public async Task<Usuario?> ValidarCredencialesAsinc(string email, string password)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .Where(u => u.Email == email)
                .FirstOrDefaultAsync();

            if (usuario == null)
                return null;

      
            if (usuario.Activo != true)  
                return null;

       
            var contrasenaVerificada = _hasher.VerifyHashedPassword(usuario, usuario.Password, password);
            bool valido = contrasenaVerificada == PasswordVerificationResult.Success;

            if (valido)
            {
                return usuario; 
            }

            return null;
        }
    }
}
