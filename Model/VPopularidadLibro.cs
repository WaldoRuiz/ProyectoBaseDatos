using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class VPopularidadLibro
{
    public decimal IdLibro { get; set; }

    public string Titulo { get; set; } = null!;

    public decimal? TotalPrestamos { get; set; }

    public decimal? TotalEjemplares { get; set; }

    public decimal? RatioUso { get; set; }
}
