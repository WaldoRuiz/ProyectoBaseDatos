using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class Usuario
{
    public decimal IdUsuario { get; set; }

    public string? Nombre { get; set; }

    public string? Apellido { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }

    public decimal? RolId { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Auditoria> Auditoria { get; set; } = new List<Auditoria>();

    public virtual ICollection<Notificacione> Notificaciones { get; set; } = new List<Notificacione>();

    public virtual ICollection<Personal> Personals { get; set; } = new List<Personal>();

    public virtual ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();

    public virtual ICollection<Reservasespacio> Reservasespacios { get; set; } = new List<Reservasespacio>();

    public virtual Role? Rol { get; set; }
}
