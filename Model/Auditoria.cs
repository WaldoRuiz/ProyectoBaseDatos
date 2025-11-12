using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Auditoria
{
    public decimal IdAuditoria { get; set; }

    public string? TablaAfectada { get; set; }

    public string? Operacion { get; set; }

    public decimal? UsuarioId { get; set; }

    public DateTime? Fecha { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
