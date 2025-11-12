using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Categoria
{
    public decimal IdCategoria { get; set; }

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<Libro> Libros { get; set; } = new List<Libro>();
}
