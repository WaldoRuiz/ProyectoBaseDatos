using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Prestamo
{
    public decimal IdPrestamo { get; set; }

    public decimal? UsuarioId { get; set; }

    public decimal? PersonaId { get; set; }

    public decimal? EjemplarId { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaDevolucion { get; set; }

    public string? Estado { get; set; }

    public virtual Ejemplare? Ejemplar { get; set; }

    public virtual ICollection<Multa> Multa { get; set; } = new List<Multa>();

    public virtual Persona? Persona { get; set; }

    public virtual ICollection<Renovacione> Renovaciones { get; set; } = new List<Renovacione>();

    public virtual Usuario? Usuario { get; set; }
}
