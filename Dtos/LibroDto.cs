using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaEscolarB.Dtos
{
    public class LibroDto
    {
        public decimal IdLibro { get; set; }
        public string Titulo { get; set; } = null!;
        public decimal? EditorialId { get; set; }
        public decimal? AñoPublicacion { get; set; }
        public bool? Activo { get; set; }
        public string? EditorialNombre { get; set; }
    }

    // DTOs para Libros
    public class LibroRegistrarDto
    {
        public string Titulo { get; set; } = null!;
        public string EditorialNombre { get; set; } = null!;
        public string EditorialPais { get; set; } = null!;
        public decimal AnioPublicacion { get; set; }
        public string CategoriasCsv { get; set; } = null!;
        public string? CategoriasDescCsv { get; set; } 
        public string AutoresCsv { get; set; } = null!;
        public string? NacionalidadesCsv { get; set; } 
        public int NumEjemplares { get; set; } = 1;
        public string CodigoPrefijo { get; set; } = "LIB";
    }

    public class LibroActualizarDto
    {
        public decimal IdLibro { get; set; }
        public string Titulo { get; set; } = null!;
        public string EditorialNombre { get; set; } = null!;
        public string EditorialPais { get; set; } = null!;
        public decimal AnioPublicacion { get; set; }
        public string CategoriasCsv { get; set; } = null!;
        public string? CategoriasDescCsv { get; set; } 
        public string AutoresCsv { get; set; } = null!;
        public string? NacionalidadesCsv { get; set; }
    }

    // DTOs para el detalle completo
    public class LibroDetalleDto
    {
        [Column("ID_LIBRO")]
        public decimal IdLibro { get; set; }

        [Column("TITULO")]
        public string Titulo { get; set; } = null!;

        [Column("ANIO_PUBLICACION")] 
        public decimal? AñoPublicacion { get; set; }

        [Column("EDITORIAL_ID")]
        public decimal? EditorialId { get; set; }

        [Column("EDITORIAL")]
        public string? Editorial { get; set; }

        [Column("ACTIVO")]
        public bool? Activo { get; set; }
    }

    public class AutorDto
    {
        [Column("ID_AUTOR")]
        public decimal IdAutor { get; set; }

        [Column("NOMBRE")]
        public string? Nombre { get; set; }

        [Column("NACIONALIDAD")]
        public string? Nacionalidad { get; set; }
    }

    public class CategoriaDto
    {
        [Column("ID_CATEGORIA")]
        public decimal IdCategoria { get; set; }

        [Column("NOMBRE")]
        public string? Nombre { get; set; }

        [Column("DESCRIPCION")]
        public string? Descripcion { get; set; }
    }

    public class EjemplarDto
    {
        [Column("ID_EJEMPLAR")]
        public decimal IdEjemplar { get; set; }

        [Column("CODIGO_BARRAS")]
        public string? CodigoBarras { get; set; }

        [Column("NUMERO_EJEMPLAR")]
        public decimal? NumeroEjemplar { get; set; }

        [Column("ESTADO")]
        public string? Estado { get; set; }

        [Column("ACTIVO")]
        public bool? Activo { get; set; }
    }

    // DTOs para Estanterías
    public class EstanteriaDto
    {
        public decimal IdEstanteria { get; set; }
        public string CodigoEstanteria { get; set; } = null!;
        public string? Pasillo { get; set; }
        public string? Descripcion { get; set; }
    }

    public class EstanteriaCrearDto
    {
        public string CodigoEstanteria { get; set; } = null!;
        public string? Pasillo { get; set; }
        public string? Descripcion { get; set; }
    }
    public class EstanteriaModificarDto
    {
        public decimal IdEstanteria { get; set; }
        public string CodigoEstanteria { get; set; } = null!;
        public string? Pasillo { get; set; }
        public string? Descripcion { get; set; }

    }

    // DTOs para Localización
    public class LocalizacionDto
    {
        public decimal IdLocalizacion { get; set; }
        public decimal? LibroId { get; set; }
        public decimal? EstanteriaId { get; set; }
        public string? Seccion { get; set; }
        public decimal? Nivel { get; set; }
        public string? Posicion { get; set; }
    }

    public class LocalizacionAsignarDto
    {
        public string CodigoEstanteria { get; set; } = null!;
        public string? Seccion { get; set; }
        public decimal? Nivel { get; set; }
        public string? Posicion { get; set; }
    }

    // DTOs para Dashboard/Reportes
    public class LibroEstanteriaDto
    {
        public decimal IdLibro { get; set; }
        public string Titulo { get; set; } = null!;
        public decimal? AnioPublicacion { get; set; }
        public decimal IdEjemplar { get; set; }
        public string? CodigoBarras { get; set; }
        public string? Estado { get; set; }
        public string CodigoEstanteria { get; set; } = null!;
        public string? Seccion { get; set; }
        public decimal? Nivel { get; set; }
        public string? Posicion { get; set; }
    }

    public class ConteoEstanteriaDto
    {
        public decimal IdEstanteria { get; set; }
        public string CodigoEstanteria { get; set; } = null!;
        public string? Pasillo { get; set; }
        public decimal LibrosLocalizados { get; set; }
    }

    public class VEstadoMulta
    {
        public int IdPersona { get; set; }
        public string PersonaNombre { get; set; }
        public string Tipo { get; set; }
        public string Carnet { get; set; }
        public int IdMulta { get; set; }
        public decimal Monto { get; set; }
        public string EstadoMulta { get; set; }
        public DateTime FechaGeneracion { get; set; }
        public decimal TotalPagado { get; set; }
        public decimal SaldoPendiente { get; set; }
        public string LibroRelacionado { get; set; }
    }

    public class VUsoEspaciosEvento
    {
        public string TipoUso { get; set; }
        public DateTime FechaHora { get; set; }
        public string Sala { get; set; }
        public string Espacio { get; set; }
        public string Persona { get; set; }
        public string PersonalReserva { get; set; }
    }
    public class VEjemplaresDisponible
    {
        public int IdEjemplar { get; set; }
        public string CodigoBarras { get; set; }
        public int NumeroEjemplar { get; set; }
        public string Estado { get; set; }
        public int IdLibro { get; set; }
        public string Titulo { get; set; }
        public string Editorial { get; set; }
        public int AñoPublicacion { get; set; }
        public string Seccion { get; set; }
        public int Nivel { get; set; }
        public string Posicion { get; set; }
        public string CodigoEstanteria { get; set; }
        public string Pasillo { get; set; }
    }

    public class VEstadisticasPersona
    {
        public int IdPersona { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Tipo { get; set; }
        public string Carnet { get; set; }
        public string GradoDepartamento { get; set; }
        public int TotalPrestamos { get; set; }
        public int TotalReservas { get; set; }
        public int TotalEventosAsistidos { get; set; }
        public int TotalSanciones { get; set; }
        public int TotalMultas { get; set; }
    }

    public class VEstadisticasPrestamo
    {
        public int Año { get; set; }
        public int Mes { get; set; }
        public int TotalPrestamos { get; set; }
        public int PrestamosActivos { get; set; }
        public int PrestamosDevueltos { get; set; }
        public int PersonasUnicas { get; set; }
        public decimal PromedioMultas { get; set; }
        public int TotalRenovaciones { get; set; }
    }

    public class VPopularidadLibro
    {
        public int IdLibro { get; set; }
        public string Titulo { get; set; }
        public string Editorial { get; set; }
        public int AñoPublicacion { get; set; }
        public int TotalPrestamos { get; set; }
        public int TotalReservas { get; set; }
        public int TotalEjemplares { get; set; }
        public int TotalAutores { get; set; }
        public int IndicePopularidad { get; set; }
        public decimal RatioUso { get; set; }
    }
}
