using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class VLibrosCompleto
{
    public decimal IdLibro { get; set; }

    public string Titulo { get; set; } = null!;

    public string? Editorial { get; set; }

    public string? Autores { get; set; }

    public string? Categorias { get; set; }

    public decimal? TotalEjemplares { get; set; }

    public decimal? EjemplaresDisponibles { get; set; }

    public decimal? EjemplaresPrestados { get; set; }

    public decimal? TotalPrestamos { get; set; }
}
