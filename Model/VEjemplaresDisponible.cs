using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class VEjemplaresDisponible
{
    public decimal IdEjemplar { get; set; }

    public string CodigoBarras { get; set; } = null!;

    public decimal? NumeroEjemplar { get; set; }

    public string? Estado { get; set; }

    public decimal IdLibro { get; set; }

    public string Titulo { get; set; } = null!;

    public string? Editorial { get; set; }

    public string? EstadoVerificado { get; set; }
}
