using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class VSancionesActiva
{
    public decimal IdSancion { get; set; }

    public decimal IdPersona { get; set; }

    public string? PersonaCompleta { get; set; }

    public string Tipo { get; set; } = null!;

    public string Carnet { get; set; } = null!;

    public string? Motivo { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public string? EstadoSancion { get; set; }

    public decimal? DiasRestantes { get; set; }
}
