using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class VEstadisticasPersona
{
    public string Tipo { get; set; } = null!;

    public decimal? TotalPersonas { get; set; }

    public decimal? Activas { get; set; }

    public decimal? AvgPrestamosActivos { get; set; }
}
