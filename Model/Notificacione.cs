using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Notificacione
{
    public decimal IdNotificacion { get; set; }

    public decimal? UsuarioId { get; set; }

    public string? Mensaje { get; set; }

    public DateTime? Fecha { get; set; }

    public bool? Leida { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
