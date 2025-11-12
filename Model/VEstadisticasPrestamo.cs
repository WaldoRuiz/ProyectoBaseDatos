using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class VEstadisticasPrestamo
{
    public decimal? Año { get; set; }

    public decimal? Mes { get; set; }

    public string? Periodo { get; set; }

    public decimal? TotalPrestamos { get; set; }

    public decimal? PrestamosActivos { get; set; }

    public decimal? PrestamosDevueltos { get; set; }

    public decimal? PrestamosRetrasados { get; set; }

    public decimal? AvgDiasRetraso { get; set; }
}
