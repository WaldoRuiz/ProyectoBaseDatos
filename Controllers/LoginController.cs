using BibliotecaEscolar.Repository.JwtRepository;
using BibliotecaEscolar.Repository.UsuarioRoleRepo.UsuarioRoleIRepo;
using BibliotecaEscolarB.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaEscolar.Controllers.UsuarioRoleController
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IJwtRepository _jwtRepository;
        private readonly IUsuarioRepo _usuarioRepo;
        public LoginController(IJwtRepository jwtRepository, IUsuarioRepo usuarioRepo)
        {
            _jwtRepository = jwtRepository;
            _usuarioRepo = usuarioRepo;
        }
        
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var usuario = await _usuarioRepo.ValidarCredencialesAsinc(loginDto.Email, loginDto.Password);
            if (usuario == null)
                return Unauthorized(new { mensaje = "Credenciales inválidas" });

            var token = _jwtRepository.GenerateToken(usuario);
            string rolNombre = usuario.Rol?.Nombre ?? "Desconocido";
            if(rolNombre != "Administrador" && rolNombre != "Empleado")
            {
                return Unauthorized(new { mensaje = "No tiene permisos para acceder al sistema" });
            }

        
            var response = new LoginResponseDto
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre ?? "",
                Email = usuario.Email ?? "",
                RolNombre = rolNombre
            };

            return Ok(new { token, usuario = response });
        }
    }
}
