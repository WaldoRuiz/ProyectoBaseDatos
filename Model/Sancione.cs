using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Sancione
{
    public decimal IdSancion { get; set; }

    public decimal? PersonaId { get; set; }

    public string? Motivo { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public virtual Persona? Persona { get; set; }
}
