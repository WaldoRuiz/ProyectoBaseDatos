using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Libro
{
    public decimal IdLibro { get; set; }

    public string Titulo { get; set; } = null!;

    public decimal? EditorialId { get; set; }

    public decimal? AñoPublicacion { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Detallespedido> Detallespedidos { get; set; } = new List<Detallespedido>();

    public virtual Editoriale? Editorial { get; set; }

    public virtual ICollection<Ejemplare> Ejemplares { get; set; } = new List<Ejemplare>();

    public virtual Localizacionlibro? Localizacionlibro { get; set; }

    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

    public virtual ICollection<Autore> Autors { get; set; } = new List<Autore>();

    public virtual ICollection<Categoria> Categoria { get; set; } = new List<Categoria>();
}
