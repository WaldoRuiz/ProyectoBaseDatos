using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Personal
{
    public decimal IdPersonal { get; set; }

    public decimal? UsuarioId { get; set; }

    public string? Puesto { get; set; }

    public DateTime? FechaContratacion { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
