using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Espaciosestudio
{
    public decimal IdEspacio { get; set; }

    public decimal? SalaId { get; set; }

    public string? Nombre { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<Reservasespacio> Reservasespacios { get; set; } = new List<Reservasespacio>();

    public virtual Sala? Sala { get; set; }
}
