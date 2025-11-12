using System.ComponentModel.DataAnnotations;

namespace BibliotecaEscolarB.Dtos
{
    public class PrestamoDto
    {
        public decimal IdPrestamo { get; set; }
        public decimal? UsuarioId { get; set; }
        public decimal? PersonaId { get; set; }
        public decimal? EjemplarId { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string? Estado { get; set; }
        public string? PersonaNombre { get; set; }
        public string? PersonaApellido { get; set; }
        public string? Carnet { get; set; }
        public string? CodigoBarras { get; set; }
        public string? Titulo { get; set; }
        public bool Vencido { get; set; }
    }
    public class PrestamoRegistrarDto
    {
        public decimal UsuarioId { get; set; }
        public decimal PersonaId { get; set; }
        public decimal EjemplarId { get; set; }
        public int Dias { get; set; }
    }

    public class PrestamoRenovarDto
    {
        public int DiasAdicionales { get; set; }
    }

   

    public class SancionDto
    {
        public decimal IdSancion { get; set; }
        public decimal? PersonaId { get; set; }
        public string? Motivo { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Carnet { get; set; }
        public string? Tipo { get; set; }
        public string? EstadoSancion { get; set; }
    }

    public class MultaDto
    {
        public decimal IdMulta { get; set; }
        public decimal? PrestamoId { get; set; }
        public decimal? Monto { get; set; }
        public string? Estado { get; set; }
        public DateTime? FechaGeneracion { get; set; }
    }

    public class AlertaPrestamoDto
    {
        public decimal IdPrestamo { get; set; }
        public decimal? UsuarioId { get; set; }
        public decimal? PersonaId { get; set; }
        public string? PersonaNombre { get; set; }
        public string? PersonaApellido { get; set; }
        public string? Carnet { get; set; }
        public string? Tipo { get; set; }
        public decimal? EjemplarId { get; set; }
        public string? CodigoBarras { get; set; }
        public decimal? LibroId { get; set; }
        public string? Titulo { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string? Estado { get; set; }
        public int? DiasParaVencer { get; set; }
        public string? Alerta { get; set; }
    }
    // DTOs para Pagos
    public class PagoDto
    {
        public decimal IdPago { get; set; }
        public decimal? MultaId { get; set; }
        public decimal? MontoPagado { get; set; }
        public DateTime? Fecha { get; set; }
        public string? PersonaNombre { get; set; }
        public string? Carnet { get; set; }
        public string? TituloLibro { get; set; }
        public decimal? MontoMulta { get; set; }
    }

    public class PagoCrearDto
    {
        [Required]
        public decimal MultaId { get; set; }
    }

    public class PagoMesDto
    {
        public decimal Mes { get; set; }
        public string? NombreMes { get; set; }
        public decimal TotalPagos { get; set; }
        public decimal TotalRecaudado { get; set; }
    }

}
