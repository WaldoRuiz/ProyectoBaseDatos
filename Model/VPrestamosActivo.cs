using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class VPrestamosActivo
{
    public decimal IdPrestamo { get; set; }

    public string? Persona { get; set; }

    public string TipoPersona { get; set; } = null!;

    public string Libro { get; set; } = null!;

    public decimal IdEjemplar { get; set; }

    public string CodigoBarras { get; set; } = null!;

    public string? UsuarioRegistrador { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaDevolucion { get; set; }

    public string? Estado { get; set; }

    public decimal? DiasRetraso { get; set; }

    public string? EstadoAmpliado { get; set; }
}
