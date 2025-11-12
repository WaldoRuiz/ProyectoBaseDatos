using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Renovacione
{
    public decimal IdRenovacion { get; set; }

    public decimal? PrestamoId { get; set; }

    public DateTime? FechaRenovacion { get; set; }

    public virtual Prestamo? Prestamo { get; set; }
}
