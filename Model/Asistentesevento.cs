using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Asistentesevento
{
    public decimal IdAsistente { get; set; }

    public decimal? EventoId { get; set; }

    public decimal? PersonaId { get; set; }

    public virtual Evento? Evento { get; set; }

    public virtual Persona? Persona { get; set; }
}
