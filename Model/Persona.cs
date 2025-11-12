using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Persona
{
    public decimal IdPersona { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public string Carnet { get; set; } = null!;

    public string? GradoDepartamento { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Asistentesevento> Asistenteseventos { get; set; } = new List<Asistentesevento>();

    public virtual ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();

    public virtual ICollection<Prestamosdigitale> Prestamosdigitales { get; set; } = new List<Prestamosdigitale>();

    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

    public virtual ICollection<Reservasespacio> Reservasespacios { get; set; } = new List<Reservasespacio>();

    public virtual ICollection<Sancione> Sanciones { get; set; } = new List<Sancione>();
}
