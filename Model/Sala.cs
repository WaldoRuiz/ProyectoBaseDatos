using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Sala
{
    public decimal IdSala { get; set; }

    public string? Nombre { get; set; }

    public decimal? Capacidad { get; set; }

    public virtual ICollection<Espaciosestudio> Espaciosestudios { get; set; } = new List<Espaciosestudio>();

    public virtual ICollection<Evento> Eventos { get; set; } = new List<Evento>();
}
