using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Multa
{
    public decimal IdMulta { get; set; }

    public decimal? PrestamoId { get; set; }

    public decimal? Monto { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaGeneracion { get; set; }

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();

    public virtual Prestamo? Prestamo { get; set; }
}
