using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class VUsuariosCompleto
{
    public decimal IdUsuario { get; set; }

    public string? Nombre { get; set; }

    public string? Apellido { get; set; }

    public string? Email { get; set; }

    public bool? UsuarioActivo { get; set; }

    public string? Rol { get; set; }

    public string? DescripcionRol { get; set; }

    public string? Puesto { get; set; }

    public DateTime? FechaContratacion { get; set; }
}
