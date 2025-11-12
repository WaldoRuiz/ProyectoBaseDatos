using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Materialesdigitale
{
    public decimal IdMaterial { get; set; }

    public string? Titulo { get; set; }

    public string? Tipo { get; set; }

    public string? Url { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Prestamosdigitale> Prestamosdigitales { get; set; } = new List<Prestamosdigitale>();
}
