using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Autore
{
    public decimal IdAutor { get; set; }

    public string? Nombre { get; set; }

    public string? Nacionalidad { get; set; }

    public virtual ICollection<Libro> Libros { get; set; } = new List<Libro>();
}
