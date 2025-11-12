using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class VPersonasCompleta
{
    public decimal IdPersona { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public string Carnet { get; set; } = null!;

    public string? GradoDepartamento { get; set; }

    public bool? Activo { get; set; }

    public string? NombreCompleto { get; set; }

    public decimal? PrestamosActivos { get; set; }

    public decimal? MultaPendiente { get; set; }
}
