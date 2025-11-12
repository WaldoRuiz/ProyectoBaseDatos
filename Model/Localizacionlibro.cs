using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Localizacionlibro
{
    public decimal IdLocalizacion { get; set; }

    public decimal? LibroId { get; set; }

    public decimal? EstanteriaId { get; set; }

    public string? Seccion { get; set; }

    public decimal? Nivel { get; set; }

    public string? Posicion { get; set; }

    public virtual Estanteria? Estanteria { get; set; }

    public virtual Libro? Libro { get; set; }
}
