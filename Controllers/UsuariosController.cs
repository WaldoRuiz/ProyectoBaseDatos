using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using BibliotecaEscolar.Repository.UsuarioRoleRepo.UsuarioRoleIRepo;
using BibliotecaEscolarB.Model;
using BibliotecaEscolarB.Dtos;

namespace BibliotecaEscolar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioRepo _uRepo;
        private readonly IMapper _mapper;
        private readonly ModelContext _context;
        public UsuariosController(IUsuarioRepo uRepo, IMapper mapper, ModelContext context)
        {
            _uRepo = uRepo;
            _mapper = mapper;
            _context = context;
        }

        [HttpGet("lista")]
        public IActionResult GetUsuarios()
        {
            var listaUsuarios = _uRepo.GetUsuarios();
            var listaUsuariosDto = new List<object>();
            foreach (var usuario in listaUsuarios)
            {
                var usuarioData = new
                {
                    IdUsuario = usuario.IdUsuario,
                    Nombre = usuario.Nombre,
                    Email = usuario.Email,
                    RolNombre = usuario.Rol?.Nombre, 
                    Activo = usuario.Activo
                };
                if (usuario.RolId ==2)
                {
                    var personal = _context.Personals.FirstOrDefault(p => p.UsuarioId == usuario.IdUsuario);
                    listaUsuariosDto.Add(new
                    {
                     
                        IdUsuario = usuario.IdUsuario,
                        Nombre = usuario.Nombre,
                        Email = usuario.Email,
                        RolNombre = usuario.Rol?.Nombre,
                        Activo = usuario.Activo,
                        Puesto = personal.Puesto,
                        FechaContratacion = personal.FechaContratacion
                        });
                    }
                else {
                    listaUsuariosDto.Add(usuarioData);
                }
            }
            return Ok(listaUsuariosDto);
        }

 
        [HttpGet("{id:int}")]
        public IActionResult GetUsuario(int id)
        {
            var usuario = _uRepo.GetUsuario(id);
            if (usuario == null)
            {
                return NotFound();
            }
            var usuarioData = new
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                RolNombre = usuario.Rol?.Nombre, 
                Activo = usuario.Activo
            };
            if ( usuario.RolId == 2)
            {
                var personal = _context.Personals.FirstOrDefault(p => p.UsuarioId == usuario.IdUsuario);
                return Ok(new
                {
                    IdUsuario = usuario.IdUsuario,
                    Nombre = usuario.Nombre,
                    Email = usuario.Email,
                    RolNombre = usuario.Rol?.Nombre,
                    Activo = usuario.Activo,
                    Puesto = personal.Puesto,
                    FechaContratacion = personal.FechaContratacion
                });
            }
                return Ok(usuarioData);      
        }

        [HttpPost("create")]
        public IActionResult CrearUsuario(CrearUsuarioDto usuarioDto)
        {
            if (usuarioDto == null) return BadRequest(ModelState);
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (string.IsNullOrEmpty(usuarioDto.Password))
            {
                ModelState.AddModelError("Password", "La contrasena es obligatoria");
                return BadRequest(ModelState);
            }
            if (_uRepo.ExisteUsuario(usuarioDto.Email))
            {
                ModelState.AddModelError("", "El usuario ya existe");
                return StatusCode(404, ModelState);
            }

            decimal? rolId = null;

            if (usuarioDto.RolNombre.Trim().Equals("Administrador", StringComparison.OrdinalIgnoreCase))
            {
                rolId = 1; 
            }
            else if (usuarioDto.RolNombre.Trim().Equals("Empleado", StringComparison.OrdinalIgnoreCase))
            {
                rolId = 2; 
            }
            else
            {
                ModelState.AddModelError("RolNombre", $"El rol '{usuarioDto.RolNombre}' no existe. Roles válidos: Administrador, Empleado");
                return BadRequest(ModelState);
            }

            var usuario = _mapper.Map<Usuario>(usuarioDto);
            usuario.RolId = rolId; 
            usuario.Activo = usuarioDto.Activo ?? true;

            if (!_uRepo.CrearUsuario(usuario))
            {
                ModelState.AddModelError("", $"Algo salió mal guardando el registro {usuario.Nombre}");
                return StatusCode(500, ModelState);
            }

            
            if (rolId == 2) 
            {
                var personal = new Personal
                {
                    UsuarioId = usuario.IdUsuario,
                    Puesto = usuarioDto.Puesto ?? "General",
                    FechaContratacion = DateTime.Now
                };
                _context.Personals.Add(personal);
                _context.SaveChanges();
            }

            return Ok(_mapper.Map<UsuarioDto>(usuario));
        }

        [HttpPut("update/{id:int}")]
        public IActionResult ActualizarUsuario(int id, ModificarUsuarioDto usuarioDto)
        {
            if (usuarioDto == null || id != usuarioDto.IdUsuario)
                return BadRequest(ModelState);

            if (!_uRepo.ExisteUsuario(id))
                return NotFound();

            if (_uRepo.ExisteUsuario(usuarioDto.Email) && _uRepo.GetUsuario(id).Email != usuarioDto.Email)
            {
                ModelState.AddModelError("", "El email ya está en uso por otro usuario");
                return BadRequest(ModelState);
            }

   
            decimal? rolId = usuarioDto.RolNombre.Trim().ToLower() switch
            {
                "administrador" => 1,
                "empleado" => 2,
                _ => null
            };

            if (rolId == null)
            {
                ModelState.AddModelError("RolNombre", $"El rol '{usuarioDto.RolNombre}' no existe. Roles válidos: Administrador, Empleado");
                return BadRequest(ModelState);
            }

            var usuarioExistente = _uRepo.GetUsuario(id);
            if (usuarioExistente == null)
                return NotFound();

     
            var usuarioActualizado = new Usuario
            {
                IdUsuario = usuarioDto.IdUsuario,
                Nombre = usuarioDto.Nombre,
                Apellido = usuarioDto.Apellido,
                Email = usuarioDto.Email,
                RolId = rolId.Value,
                Activo = usuarioDto.Activo ?? true,
                Password = usuarioDto.Password 
            };

            if (!_uRepo.ActualizarUsuario(usuarioActualizado))
            {
                ModelState.AddModelError("", $"Error al actualizar el usuario {usuarioDto.Nombre}");
                return StatusCode(500, ModelState);
            }

            return Ok("Usuario actualizado correctamente");
        }

        [HttpDelete("Inabilitar/{id:int}")]
        public IActionResult DeleteUsuario(int id)
        {
            if (!_uRepo.ExisteUsuario(id))
            {
                return NotFound();
            }
            var usuario = _uRepo.GetUsuario(id);
            if (!_uRepo.DeshabilitarUsuario(id))
            {
                ModelState.AddModelError("", $"Algo salió mal deshabilitando el registro {usuario.Nombre}");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }
        [HttpPut("Habilitar/{id:int}")]
        public IActionResult HabilitarUsuario(int id)
        {
            if (!_uRepo.ExisteUsuario(id))
            {
                return NotFound();
            }
            var usuario = _uRepo.GetUsuario(id);
            if (!_uRepo.abilitarUsuario(id))
            {
                ModelState.AddModelError("", $"Algo salió mal habilitando el registro {usuario.Nombre}");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }
    }
}
