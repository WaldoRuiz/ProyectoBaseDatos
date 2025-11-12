using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Prestamosdigitale
{
    public decimal IdPrestamoDigital { get; set; }

    public decimal? PersonaId { get; set; }

    public decimal? MaterialId { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public virtual Materialesdigitale? Material { get; set; }

    public virtual Persona? Persona { get; set; }
}
