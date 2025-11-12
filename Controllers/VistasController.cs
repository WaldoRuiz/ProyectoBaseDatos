using BibliotecaEscolarB.Dtos;
using BibliotecaEscolarB.Model;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;
using VEjemplaresDisponible = BibliotecaEscolarB.Dtos.VEjemplaresDisponible;
using VEstadisticasPersona = BibliotecaEscolarB.Dtos.VEstadisticasPersona;
using VEstadisticasPrestamo = BibliotecaEscolarB.Dtos.VEstadisticasPrestamo;
using VPopularidadLibro = BibliotecaEscolarB.Model.VPopularidadLibro;

namespace BibliotecaEscolarB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VistasController : ControllerBase
    {
        private readonly ModelContext _context;
        private readonly IConfiguration _configuration;
        public VistasController(ModelContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        

        [HttpGet("estado-multas")]
        public async Task<IActionResult> GetEstadoMultas()
        {
            using var connection = new OracleConnection(_configuration.GetConnectionString("DefaultConnection"));

            var query = @"
        SELECT 
            per.id_persona as IdPersona,
            per.nombre || ' ' || per.apellido as PersonaNombre,
            per.tipo as Tipo,
            per.carnet as Carnet,
            m.id_multa as IdMulta,
            m.monto as Monto,
            m.estado as EstadoMulta,
            m.fecha_generacion as FechaGeneracion,
            COALESCE(SUM(pa.monto_pagado), 0) as TotalPagado,
            (m.monto - COALESCE(SUM(pa.monto_pagado), 0)) as SaldoPendiente,
            l.titulo as LibroRelacionado
        FROM Multas m
        INNER JOIN Prestamos pre ON m.prestamo_id = pre.id_prestamo
        INNER JOIN Personas per ON pre.persona_id = per.id_persona
        INNER JOIN Ejemplares e ON pre.ejemplar_id = e.id_ejemplar
        INNER JOIN Libros l ON e.libro_id = l.id_libro
        LEFT JOIN Pagos pa ON m.id_multa = pa.multa_id
        WHERE per.activo = 1
        GROUP BY per.id_persona, per.nombre, per.apellido, per.tipo, per.carnet, 
                 m.id_multa, m.monto, m.estado, m.fecha_generacion, l.titulo
        ORDER BY (m.monto - COALESCE(SUM(pa.monto_pagado), 0)) DESC";

            var estadoMultas = await connection.QueryAsync<VEstadoMulta>(query);
            return Ok(estadoMultas);
        }

        [HttpGet("uso-espacios-eventos")]
        public async Task<IActionResult> GetUsoEspaciosEventos()
        {
            using var connection = new OracleConnection(_configuration.GetConnectionString("DefaultConnection"));

            var query = @"
        SELECT * FROM (
            SELECT 
                'RESERVA' as TipoUso,
                re.fecha_hora as FechaHora,
                s.nombre as Sala,
                esp.nombre as Espacio,
                p.nombre || ' ' || p.apellido as Persona,
                u.nombre || ' ' || u.apellido as PersonalReserva
            FROM ReservasEspacios re
            INNER JOIN EspaciosEstudio esp ON re.espacio_id = esp.id_espacio
            INNER JOIN Salas s ON esp.sala_id = s.id_sala
            INNER JOIN Personas p ON re.persona_id = p.id_persona
            INNER JOIN Usuarios u ON re.usuario_id = u.id_usuario

            UNION ALL

            SELECT 
                'EVENTO' as TipoUso,
                ev.fecha as FechaHora,
                s.nombre as Sala,
                ev.nombre as Espacio,
                p.nombre || ' ' || p.apellido as Persona,
                'EVENTO INSTITUCIONAL' as PersonalReserva
            FROM AsistentesEventos ae
            INNER JOIN Eventos ev ON ae.evento_id = ev.id_evento
            INNER JOIN Salas s ON ev.sala_id = s.id_sala
            INNER JOIN Personas p ON ae.persona_id = p.id_persona
        ) ORDER BY FechaHora DESC";

            var usoEspacios = await connection.QueryAsync<VUsoEspaciosEvento>(query);
            return Ok(usoEspacios);
        }
        [HttpGet("Ejemplares-Disponibles")]
        public async Task<IActionResult> GetEjemplaresDisponibles()
        {
            using var connection = new OracleConnection(_configuration.GetConnectionString("DefaultConnection"));

            var query = @"
        SELECT 
            e.id_ejemplar as IdEjemplar,
            e.codigo_barras as CodigoBarras,
            e.numero_ejemplar as NumeroEjemplar,
            e.estado as Estado,
            l.id_libro as IdLibro,
            l.titulo as Titulo,
            ed.nombre as Editorial,
            l.año_publicacion as AñoPublicacion,
            loc.seccion as Seccion,
            loc.nivel as Nivel,
            loc.posicion as Posicion,
            est.codigo_estanteria as CodigoEstanteria,
            est.pasillo as Pasillo
        FROM Ejemplares e
        INNER JOIN Libros l ON e.libro_id = l.id_libro
        INNER JOIN Editoriales ed ON l.editorial_id = ed.id_editorial
        LEFT JOIN LocalizacionLibros loc ON l.id_libro = loc.libro_id
        LEFT JOIN Estanterias est ON loc.estanteria_id = est.id_estanteria
        WHERE e.estado = 'DISPONIBLE' 
        AND e.activo = 1 
        AND l.activo = 1";

            var ejemplares = await connection.QueryAsync<VEjemplaresDisponible>(query);
            return Ok(ejemplares);
        }

        [HttpGet("Estadisticas-Personas")]
        public async Task<IActionResult> GetEstadisticasPersonas()
        {
            using var connection = new OracleConnection(_configuration.GetConnectionString("DefaultConnection"));

            var query = @"
        SELECT 
            p.id_persona as IdPersona,
            p.nombre as Nombre,
            p.apellido as Apellido,
            p.tipo as Tipo,
            p.carnet as Carnet,
            p.grado_departamento as GradoDepartamento,
            COUNT(DISTINCT pre.id_prestamo) as TotalPrestamos,
            COUNT(DISTINCT res.id_reserva) as TotalReservas,
            COUNT(DISTINCT ae.id_asistente) as TotalEventosAsistidos,
            COUNT(DISTINCT s.id_sancion) as TotalSanciones,
            COUNT(DISTINCT m.id_multa) as TotalMultas
        FROM Personas p
        LEFT JOIN Prestamos pre ON p.id_persona = pre.persona_id
        LEFT JOIN Reservas res ON p.id_persona = res.persona_id
        LEFT JOIN AsistentesEventos ae ON p.id_persona = ae.persona_id
        LEFT JOIN Sanciones s ON p.id_persona = s.persona_id
        LEFT JOIN Prestamos pre_m ON p.id_persona = pre_m.persona_id
        LEFT JOIN Multas m ON pre_m.id_prestamo = m.prestamo_id
        WHERE p.activo = 1
        GROUP BY p.id_persona, p.nombre, p.apellido, p.tipo, p.carnet, p.grado_departamento";

            var estadisticas = await connection.QueryAsync<VEstadisticasPersona>(query);
            return Ok(estadisticas);
        }

        [HttpGet("Estadisticas-Prestamos")]
        public async Task<IActionResult> GetEstadisticasPrestamos()
        {
            using var connection = new OracleConnection(_configuration.GetConnectionString("DefaultConnection"));

            var query = @"
        SELECT 
            EXTRACT(YEAR FROM p.fecha_inicio) as Año,
            EXTRACT(MONTH FROM p.fecha_inicio) as Mes,
            COUNT(*) as TotalPrestamos,
            COUNT(CASE WHEN p.estado = 'ACTIVO' THEN 1 END) as PrestamosActivos,
            COUNT(CASE WHEN p.estado = 'DEVUELTO' THEN 1 END) as PrestamosDevueltos,
            COUNT(DISTINCT p.persona_id) as PersonasUnicas,
            CAST(AVG(COALESCE(m.monto, 0)) AS NUMBER(10,2)) as PromedioMultas,
            COUNT(r.id_renovacion) as TotalRenovaciones
        FROM Prestamos p
        LEFT JOIN Multas m ON p.id_prestamo = m.prestamo_id
        LEFT JOIN Renovaciones r ON p.id_prestamo = r.prestamo_id
        GROUP BY EXTRACT(YEAR FROM p.fecha_inicio), EXTRACT(MONTH FROM p.fecha_inicio)
        ORDER BY EXTRACT(YEAR FROM p.fecha_inicio) DESC, EXTRACT(MONTH FROM p.fecha_inicio) DESC";

            var estadisticas = await connection.QueryAsync<VEstadisticasPrestamo>(query);
            return Ok(estadisticas);
        }

        [HttpGet("popularidad-libros")]
        public async Task<IActionResult> GetPopularidadLibros()
        {
            using var connection = new OracleConnection(_configuration.GetConnectionString("DefaultConnection"));

            var query = @"
        SELECT 
            l.id_libro as IdLibro,
            l.titulo as Titulo,
            ed.nombre as Editorial,
            l.año_publicacion as AñoPublicacion,
            COUNT(DISTINCT p.id_prestamo) as TotalPrestamos,
            COUNT(DISTINCT r.id_reserva) as TotalReservas,
            COUNT(DISTINCT e.id_ejemplar) as TotalEjemplares,
            COUNT(DISTINCT la.autor_id) as TotalAutores,
            (COUNT(DISTINCT p.id_prestamo) * 2 + COUNT(DISTINCT r.id_reserva)) as IndicePopularidad,
            CASE 
                WHEN COUNT(DISTINCT e.id_ejemplar) > 0 
                THEN ROUND((COUNT(DISTINCT p.id_prestamo) * 100.0 / COUNT(DISTINCT e.id_ejemplar)), 2)
                ELSE 0 
            END as RatioUso
        FROM Libros l
        INNER JOIN Editoriales ed ON l.editorial_id = ed.id_editorial
        LEFT JOIN Ejemplares e ON l.id_libro = e.libro_id AND e.activo = 1
        LEFT JOIN Prestamos p ON e.id_ejemplar = p.ejemplar_id
        LEFT JOIN Reservas r ON l.id_libro = r.libro_id
        LEFT JOIN LibrosAutores la ON l.id_libro = la.libro_id
        WHERE l.activo = 1
        GROUP BY l.id_libro, l.titulo, ed.nombre, l.año_publicacion
        ORDER BY (COUNT(DISTINCT p.id_prestamo) * 2 + COUNT(DISTINCT r.id_reserva)) DESC";

            var popularidad = await connection.QueryAsync<VPopularidadLibro>(query);
            return Ok(popularidad);
        }
    }
}
