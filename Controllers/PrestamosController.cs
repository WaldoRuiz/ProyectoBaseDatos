using BibliotecaEscolarB.Dtos;
using BibliotecaEscolarB.Model;
using Dapper;
using Dapper.Oracle;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace BibliotecaEscolarB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrestamosController : ControllerBase
    {
        private readonly ModelContext _context;
        private readonly IConfiguration _config;

        public PrestamosController(ModelContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // ✅ REGISTRAR PRÉSTAMO
        [HttpPost]
        public async Task<IActionResult> RegistrarPrestamo([FromBody] PrestamoRegistrarDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_usuario_id", dto.UsuarioId);
            parameters.Add("p_persona_id", dto.PersonaId);
            parameters.Add("p_ejemplar_id", dto.EjemplarId);
            parameters.Add("p_dias", dto.Dias);
            parameters.Add("p_id_prestamo", dbType: OracleMappingType.Decimal, direction: ParameterDirection.Output);

            try
            {
                await connection.ExecuteAsync("sp_registrar_prestamo", parameters, commandType: CommandType.StoredProcedure);

                var idPrestamo = parameters.Get<decimal>("p_id_prestamo");
                return Ok(new
                {
                    Message = "✅ Préstamo registrado correctamente.",
                    IdPrestamo = idPrestamo
                });
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ RENOVAR PRÉSTAMO
        [HttpPut("{id}/renovar")]
        public async Task<IActionResult> RenovarPrestamo(decimal id, [FromBody] PrestamoRenovarDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_prestamo", id);
            parameters.Add("p_dias_adic", dto.DiasAdicionales);

            try
            {
                await connection.ExecuteAsync("sp_renovar_prestamo", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Préstamo renovado correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ REGISTRAR DEVOLUCIÓN
        [HttpPut("{id}/devolver")]
        public async Task<IActionResult> RegistrarDevolucion(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_prestamo", id);

            try
            {
                await connection.ExecuteAsync("sp_registrar_devolucion", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Devolución registrada correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ BUSCAR PRÉSTAMOS (SIN DYNAMIC - MÁS SEGURO)
        [HttpGet]
        public async Task<IActionResult> BuscarPrestamos(string? criterio = null, string? valor = null)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_criterio", criterio);
            parameters.Add("p_valor", valor);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                // Usar una clase específica en lugar de dynamic
                var prestamos = await connection.QueryAsync<PrestamoDto>(
                    "sp_buscar_prestamos",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return Ok(prestamos);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ ALERTAS DE PRÉSTAMOS (CORREGIDO)
        [HttpGet("alertas")]
        public async Task<IActionResult> ObtenerAlertasPrestamos(string? tipo = null, int? dias = null)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_tipo", tipo);
            parameters.Add("p_dias", dias);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var alertasRows = await connection.QueryAsync<dynamic>(
                    "sp_buscar_alertas_prestamos",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var alertas = alertasRows.Select(row => new AlertaPrestamoDto
                {
                    IdPrestamo = Convert.ToDecimal(row.ID_PRESTAMO),
                    UsuarioId = row.USUARIO_ID == null ? null : Convert.ToDecimal(row.USUARIO_ID),
                    PersonaId = row.PERSONA_ID == null ? null : Convert.ToDecimal(row.PERSONA_ID),
                    PersonaNombre = row.PERSONA_NOMBRE?.ToString(),
                    PersonaApellido = row.PERSONA_APELLIDO?.ToString(),
                    Carnet = row.CARNET?.ToString(),
                    Tipo = row.TIPO?.ToString(),
                    EjemplarId = row.EJEMPLAR_ID == null ? null : Convert.ToDecimal(row.EJEMPLAR_ID),
                    CodigoBarras = row.CODIGO_BARRAS?.ToString(),
                    LibroId = row.LIBRO_ID == null ? null : Convert.ToDecimal(row.LIBRO_ID),
                    Titulo = row.TITULO?.ToString(),
                    FechaInicio = row.FECHA_INICIO == null ? null : Convert.ToDateTime(row.FECHA_INICIO),
                    FechaDevolucion = row.FECHA_DEVOLUCION == null ? null : Convert.ToDateTime(row.FECHA_DEVOLUCION),
                    Estado = row.ESTADO?.ToString(),
                    DiasParaVencer = row.DIAS_PARA_VENCER == null ? null : Convert.ToInt32(row.DIAS_PARA_VENCER),
                    Alerta = row.ALERTA?.ToString()
                }).ToList();

                return Ok(alertas);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ RESUMEN DE ALERTAS
        [HttpGet("alertas/resumen")]
        public async Task<IActionResult> ObtenerResumenAlertas()
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_hoy", dbType: OracleMappingType.Decimal, direction: ParameterDirection.Output);
            parameters.Add("p_manana", dbType: OracleMappingType.Decimal, direction: ParameterDirection.Output);
            parameters.Add("p_vencidos", dbType: OracleMappingType.Decimal, direction: ParameterDirection.Output);
            parameters.Add("p_prox3", dbType: OracleMappingType.Decimal, direction: ParameterDirection.Output);

            try
            {
                await connection.ExecuteAsync("sp_resumen_alertas_prestamos", parameters, commandType: CommandType.StoredProcedure);

                var resumen = new
                {
                    Hoy = parameters.Get<decimal>("p_hoy"),
                    Manana = parameters.Get<decimal>("p_manana"),
                    Vencidos = parameters.Get<decimal>("p_vencidos"),
                    Proximos3Dias = parameters.Get<decimal>("p_prox3")
                };

                return Ok(resumen);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }
    }
}
