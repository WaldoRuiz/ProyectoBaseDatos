using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Estanteria
{
    public decimal IdEstanteria { get; set; }

    public string CodigoEstanteria { get; set; } = null!;

    public string? Pasillo { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<Localizacionlibro> Localizacionlibros { get; set; } = new List<Localizacionlibro>();
}
