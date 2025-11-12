using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Reserva
{
    public decimal IdReserva { get; set; }

    public decimal? PersonaId { get; set; }

    public decimal? LibroId { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Estado { get; set; }

    public virtual Libro? Libro { get; set; }

    public virtual Persona? Persona { get; set; }
}
