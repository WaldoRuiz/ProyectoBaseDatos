using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Editoriale
{
    public decimal IdEditorial { get; set; }

    public string? Nombre { get; set; }

    public string? Pais { get; set; }

    public virtual ICollection<Libro> Libros { get; set; } = new List<Libro>();
}
