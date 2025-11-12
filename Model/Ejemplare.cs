using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaEscolarB.Model;

public partial class Ejemplare
{
    [Column("ID_EJEMPLAR")]
    public decimal IdEjemplar { get; set; }

    public decimal? LibroId { get; set; }
    [Column("CODIGO_BARRAS")]
    public string CodigoBarras { get; set; } = null!;
    [Column("NUMERO_EJEMPLAR")]
    public decimal? NumeroEjemplar { get; set; }
    [Column("ESTADO")]
    public string? Estado { get; set; }

    public DateTime? FechaAdquisicion { get; set; }
    [Column("ACTIVO")]
    public bool? Activo { get; set; }

    public virtual Libro? Libro { get; set; }

    public virtual ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
}
