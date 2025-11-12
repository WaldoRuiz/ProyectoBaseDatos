using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Reservasespacio
{
    public decimal IdReservaEspacio { get; set; }

    public decimal? UsuarioId { get; set; }

    public decimal? PersonaId { get; set; }

    public decimal? EspacioId { get; set; }

    public DateTime? FechaHora { get; set; }

    public virtual Espaciosestudio? Espacio { get; set; }

    public virtual Persona? Persona { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
