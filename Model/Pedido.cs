using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Pedido
{
    public decimal IdPedido { get; set; }

    public decimal? ProveedorId { get; set; }

    public DateTime? Fecha { get; set; }

    public decimal? Total { get; set; }

    public virtual ICollection<Detallespedido> Detallespedidos { get; set; } = new List<Detallespedido>();

    public virtual Proveedore? Proveedor { get; set; }
}
