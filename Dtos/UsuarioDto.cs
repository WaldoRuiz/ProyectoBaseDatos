using System.ComponentModel.DataAnnotations;

namespace BibliotecaEscolarB.Dtos
{
    public class UsuarioDto
    {
        public decimal IdUsuario { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? RolNombre { get; set; }
        public bool? Activo { get; set; }
        public DateTime? FechaContratacion { get; set; }
    }
    public class CrearUsuarioDto
    {
        public decimal IdUsuario { get; set; }

        public string? Nombre { get; set; }

        public string? Apellido { get; set; }

        public string? Email { get; set; }
        [Required(ErrorMessage = "La contrasena es obligatoria")]
        public string? Password { get; set; }

        public string RolNombre { get; set; } = null!; // "Administrador" o "Empleado"

        public bool? Activo { get; set; }
        public string? Puesto { get; set; } 
    }
    public class ModificarUsuarioDto
    {
        public decimal IdUsuario { get; set; }

        public string? Nombre { get; set; }

        public string? Apellido { get; set; }

        public string? Email { get; set; }

        public string? Password { get; set; }

        public string RolNombre { get; set; } = null!;

        public bool? Activo { get; set; }
        public string? Puesto { get; set; }
    }
    public class LoginDto
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
    public class LoginResponseDto
    {
        public decimal IdUsuario { get; set; }
        public string Nombre { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string RolNombre { get; set; } = null!;
    }
}
