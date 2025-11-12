using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Pago
{
    public decimal IdPago { get; set; }

    public decimal? MultaId { get; set; }

    public decimal? MontoPagado { get; set; }

    public DateTime? Fecha { get; set; }

    public virtual Multa? Multa { get; set; }
}
