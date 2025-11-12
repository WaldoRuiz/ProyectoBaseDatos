namespace BibliotecaEscolarB.Dtos
{
    public class EventosDto
    {
        public decimal IdEvento { get; set; }
        public string? Nombre { get; set; }
        public DateTime? Fecha { get; set; }
        public decimal? SalaId { get; set; }
        public bool Activo { get; set; }
        public string? Sala { get; set; }
    }
    // DTOs para Eventos
    public class EventoCrearDto
    {
        public string Nombre { get; set; } = null!;
        public DateTime Fecha { get; set; }
        public decimal SalaId { get; set; }
    }

    public class EventoActualizarDto
    {
        public decimal IdEvento { get; set; }
        public string Nombre { get; set; } = null!;
        public DateTime Fecha { get; set; }
        public decimal SalaId { get; set; }
        public int Activo { get; set; }
    }

    public class AsistenteEventoDto
    {
        public decimal IdEvento { get; set; }
        public decimal PersonaId { get; set; }
    }

    public class AsistenteDto
    {
        public decimal IdAsistente { get; set; }
        public decimal? PersonaId { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Carnet { get; set; }
        public string? Tipo { get; set; }
    }

    public class ReporteAforoDto
    {
        public decimal IdEvento { get; set; }
        public string? Nombre { get; set; }
        public DateTime? Fecha { get; set; }
        public string? Sala { get; set; }
        public decimal? Capacidad { get; set; }
        public decimal? Asistentes { get; set; }
        public decimal? AforoDisponible { get; set; }
        public bool Activo { get; set; }
    }

    // DTOs para Reservas de Espacios
    public class ReservaEspacioCrearDto
    {
        public decimal UsuarioId { get; set; }
        public decimal PersonaId { get; set; }
        public decimal EspacioId { get; set; }
        public DateTime FechaHora { get; set; }
    }

    public class ReservaEspacioDto
    {
        public decimal IdReserva { get; set; }
        public DateTime FechaHora { get; set; }
        public decimal PersonaId { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Carnet { get; set; }
        public decimal EspacioId { get; set; }
        public string? EspacioNombre { get; set; }
        public decimal SalaId { get; set; }
        public string? SalaNombre { get; set; }
    }

    // DTOs para Proveedores
    public class ProveedorCrearDto
    {
        public string Nombre { get; set; } = null!;
        public string? Contacto { get; set; }
    }

    public class ProveedorActualizarDto
    {
        public decimal IdProveedor { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Contacto { get; set; }
        public int Activo { get; set; }
    }

    public class ProveedorDto
    {
        public decimal IdProveedor { get; set; }
        public string? Nombre { get; set; }
        public string? Contacto { get; set; }
        public bool? Activo { get; set; }
    }

    // DTOs para Pedidos
    public class PedidoCrearDto
    {
        public decimal ProveedorId { get; set; }
        public DateTime Fecha { get; set; }

    }

    public class PedidoActualizarDto
    {
        public decimal IdPedido { get; set; }
        public decimal ProveedorId { get; set; }
        public DateTime Fecha { get; set; }
    }

    public class PedidoDto
    {
        public decimal IdPedido { get; set; }
        public decimal? ProveedorId { get; set; }
        public DateTime? Fecha { get; set; }
        public decimal? Total { get; set; }
        public string? Proveedor { get; set; }
    }

    public class DetallePedidoCrearDto
    {
        public decimal LibroId { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Precio { get; set; }
    }

    public class DetallePedidoActualizarDto
    {
        public decimal IdDetallePedido { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Precio { get; set; }
    }

    public class DetallePedidoDto
    {
        public decimal IdDetallePedido { get; set; }
        public decimal? PedidoId { get; set; }
        public decimal? LibroId { get; set; }
        public decimal? Cantidad { get; set; }
        public decimal? Precio { get; set; }
        public string? Titulo { get; set; }
        public decimal? AnioPublicacion { get; set; }
        public decimal? Subtotal { get; set; }
    }

    // DTOs para Materiales Digitales
    public class MaterialDigitalCrearDto
    {
        public string Titulo { get; set; } = null!;
        public string Tipo { get; set; } = null!;
        public string Url { get; set; } = null!;
    }

    public class MaterialDigitalActualizarDto
    {
        public decimal IdMaterial { get; set; }
        public string Titulo { get; set; } = null!;
        public string Tipo { get; set; } = null!;
        public string Url { get; set; } = null!;
        public int Activo { get; set; }
    }

    public class MaterialDigitalDto
    {
        public decimal IdMaterial { get; set; }
        public string? Titulo { get; set; }
        public string? Tipo { get; set; }
        public string? Url { get; set; }
        public bool? Activo { get; set; }
    }

    // DTOs para Préstamos Digitales
    public class PrestamoDigitalRegistrarDto
    {
        public decimal PersonaId { get; set; }
        public decimal MaterialId { get; set; }
        public int Dias { get; set; }
    }

    public class PrestamoDigitalRenovarDto
    {
        public decimal IdPrestamoDigital { get; set; }
        public int DiasAdicionales { get; set; }
    }

    public class PrestamoDigitalDto
    {
        public decimal IdPrestamoDigital { get; set; }
        public decimal? PersonaId { get; set; }
        public decimal? MaterialId { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Carnet { get; set; }
        public string? Titulo { get; set; }
        public string? Tipo { get; set; }
        public string? Url { get; set; }
    }

    // DTOs para Notificaciones
    public class NotificacionCrearDto
    {
        public decimal UsuarioId { get; set; }
        public string Mensaje { get; set; } = null!;
    }

    public class NotificacionDto
    {
        public decimal IdNotificacion { get; set; }
        public decimal? UsuarioId { get; set; }
        public string? Mensaje { get; set; }
        public DateTime? Fecha { get; set; }
        public bool? Leida { get; set; }
    }
}
