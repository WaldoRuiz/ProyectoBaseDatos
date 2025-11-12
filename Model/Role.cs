using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Role
{
    public decimal IdRol { get; set; }

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
