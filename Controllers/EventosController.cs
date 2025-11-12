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
    public class EventosController : ControllerBase
    {
        private readonly ModelContext _context;
        private readonly IConfiguration _config;

        public EventosController(ModelContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost]
        public async Task<IActionResult> CrearEvento([FromBody] EventoCrearDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_nombre", dto.Nombre);
            parameters.Add("p_fecha", dto.Fecha);
            parameters.Add("p_sala_id", dto.SalaId);
            parameters.Add("p_id_evento", dbType: OracleMappingType.Decimal, direction: ParameterDirection.Output);

            try
            {
                await connection.ExecuteAsync("sp_crear_evento", parameters, commandType: CommandType.StoredProcedure);

                var idEvento = parameters.Get<decimal>("p_id_evento");
                return Ok(new
                {
                    Message = "✅ Evento creado correctamente.",
                    IdEvento = idEvento
                });
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarEvento(decimal id, [FromBody] EventoActualizarDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_evento", id);
            parameters.Add("p_nombre", dto.Nombre);
            parameters.Add("p_fecha", dto.Fecha);
            parameters.Add("p_sala_id", dto.SalaId);
            parameters.Add("p_activo", dto.Activo);

            try
            {
                await connection.ExecuteAsync("sp_actualizar_evento", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Evento actualizado correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        [HttpPut("{id}/cancelar")]
        public async Task<IActionResult> CancelarEvento(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_evento", id);

            try
            {
                await connection.ExecuteAsync("sp_cancelar_evento", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Evento cancelado correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }


        [HttpGet]
        public async Task<IActionResult> BuscarEventos(string? criterio = null, string? valor = null,
            DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_criterio", criterio);
            parameters.Add("p_valor", valor);
            parameters.Add("p_fi", fechaInicio);
            parameters.Add("p_ff", fechaFin);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var eventosRows = await connection.QueryAsync<dynamic>(
                    "sp_buscar_eventos",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var eventos = eventosRows.Select(row => new EventosDto
                {
                    IdEvento = row.ID_EVENTO,
                    Nombre = row.NOMBRE,
                    Fecha = row.FECHA,
                    SalaId = row.SALA_ID,
                    Activo = row.ACTIVO == 1,
                    Sala = row.SALA
                }).ToList();

                return Ok(eventos);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }


        [HttpPost("{id}/asistentes")]
        public async Task<IActionResult> AgregarAsistente(decimal id, [FromBody] AsistenteEventoDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_evento_id", id);
            parameters.Add("p_persona_id", dto.PersonaId);
            parameters.Add("p_id_asistente", dbType: OracleMappingType.Decimal, direction: ParameterDirection.Output);

            try
            {
                await connection.ExecuteAsync("sp_agregar_asistente_evento", parameters, commandType: CommandType.StoredProcedure);

                var idAsistente = parameters.Get<decimal>("p_id_asistente");
                return Ok(new
                {
                    Message = "✅ Asistente agregado correctamente.",
                    IdAsistente = idAsistente
                });
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        [HttpGet("{id}/asistentes")]
        public async Task<IActionResult> ListarAsistentes(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_evento_id", id);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var asistentesRows = await connection.QueryAsync<dynamic>(
                    "sp_listar_asistentes_evento",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var asistentes = asistentesRows.Select(row => new AsistenteDto
                {
                    IdAsistente = row.ID_ASISTENTE,
                    PersonaId = row.ID_PERSONA,
                    Nombre = row.NOMBRE,
                    Apellido = row.APELLIDO,
                    Carnet = row.CARNET,
                    Tipo = row.TIPO
                }).ToList();

                return Ok(asistentes);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

   
        [HttpDelete("asistentes/{idAsistente}")]
        public async Task<IActionResult> QuitarAsistente(decimal idAsistente)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_asistente", idAsistente);

            try
            {
                await connection.ExecuteAsync("sp_quitar_asistente_evento", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Asistente quitado correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }


        [HttpGet("{id}/aforo-disponible")]
        public async Task<IActionResult> ObtenerAforoDisponible(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            try
            {
                var aforo = await connection.QueryFirstOrDefaultAsync<decimal?>(
                    "SELECT fn_aforo_disponible_evento(:id) FROM DUAL",
                    new { id });

                return Ok(new { AforoDisponible = aforo });
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        [HttpGet("reportes/aforo")]
        public async Task<IActionResult> ReporteAforoEventos(DateTime fechaInicio, DateTime fechaFin)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_fi", fechaInicio);
            parameters.Add("p_ff", fechaFin);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var reporteRows = await connection.QueryAsync<dynamic>(
                    "sp_reporte_aforo_eventos",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var reporte = reporteRows.Select(row => new ReporteAforoDto
                {
                    IdEvento = row.ID_EVENTO,
                    Nombre = row.NOMBRE,
                    Fecha = row.FECHA,
                    Sala = row.SALA,
                    Capacidad = row.CAPACIDAD,
                    Asistentes = row.ASISTENTES,
                    AforoDisponible = row.AFORO_DISPONIBLE,
                    Activo = row.ACTIVO == 1
                }).ToList();

                return Ok(reporte);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }
    }
}
