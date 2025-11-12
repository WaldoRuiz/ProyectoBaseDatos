using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class VMultasPendiente
{
    public decimal IdMulta { get; set; }

    public decimal IdPersona { get; set; }

    public string? Persona { get; set; }

    public string Tipo { get; set; } = null!;

    public string Libro { get; set; } = null!;

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaDevolucion { get; set; }

    public decimal? Monto { get; set; }

    public string? EstadoMulta { get; set; }

    public DateTime? FechaGeneracion { get; set; }

    public decimal? TotalPagado { get; set; }

    public decimal? SaldoPendiente { get; set; }
}
