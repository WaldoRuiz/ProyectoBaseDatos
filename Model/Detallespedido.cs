using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Detallespedido
{
    public decimal IdDetallePedido { get; set; }

    public decimal? PedidoId { get; set; }

    public decimal? LibroId { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal? Precio { get; set; }

    public virtual Libro? Libro { get; set; }

    public virtual Pedido? Pedido { get; set; }
}
