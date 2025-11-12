using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Proveedore
{
    public decimal IdProveedor { get; set; }

    public string? Nombre { get; set; }

    public string? Contacto { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
