using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Evento
{
    public decimal IdEvento { get; set; }

    public string? Nombre { get; set; }

    public DateTime? Fecha { get; set; }

    public decimal? SalaId { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Asistentesevento> Asistenteseventos { get; set; } = new List<Asistentesevento>();

    public virtual Sala? Sala { get; set; }
}
