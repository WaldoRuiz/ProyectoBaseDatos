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
    public class NotificacionesController : ControllerBase
    {
        private readonly ModelContext _context;
        private readonly IConfiguration _config;

        public NotificacionesController(ModelContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // ✅ CREAR NOTIFICACIÓN
        [HttpPost]
        public async Task<IActionResult> CrearNotificacion([FromBody] NotificacionCrearDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_usuario_id", dto.UsuarioId);
            parameters.Add("p_mensaje", dto.Mensaje);

            try
            {
                await connection.ExecuteAsync("sp_crear_notificacion", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Notificación creada correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ MARCAR NOTIFICACIÓN COMO LEÍDA
        [HttpPut("{id}/leer")]
        public async Task<IActionResult> MarcarNotificacionLeida(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_notificacion", id);

            try
            {
                await connection.ExecuteAsync("sp_marcar_notificacion_leida", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Notificación marcada como leída.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ MARCAR TODAS COMO LEÍDAS
        [HttpPut("usuario/{usuarioId}/marcar-todas")]
        public async Task<IActionResult> MarcarTodasLeidas(decimal usuarioId)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_usuario_id", usuarioId);

            try
            {
                await connection.ExecuteAsync("sp_marcar_todas_leidas", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Todas las notificaciones marcadas como leídas.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ OBTENER NOTIFICACIONES
        [HttpGet("usuario/{usuarioId}")]
        public async Task<IActionResult> ObtenerNotificaciones(decimal usuarioId, bool soloNoLeidas = true)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_usuario_id", usuarioId);
            parameters.Add("p_solo_no_leidas", soloNoLeidas ? 1 : 0);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var notificaciones = await connection.QueryAsync<NotificacionDto>(
                    "sp_obtener_notificaciones",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return Ok(notificaciones);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ CONTAR NOTIFICACIONES NO LEÍDAS
        [HttpGet("usuario/{usuarioId}/contar-no-leidas")]
        public async Task<IActionResult> ContarNotificacionesNoLeidas(decimal usuarioId)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            try
            {
                var count = await connection.QueryFirstOrDefaultAsync<int>(
                    "SELECT fn_contar_notificaciones_no_leidas(:usuarioId) FROM DUAL",
                    new { usuarioId });

                return Ok(new { Count = count });
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ LIMPIAR NOTIFICACIONES ANTIGUAS
        [HttpDelete("limpiar-antiguas")]
        public async Task<IActionResult> LimpiarNotificacionesAntiguas()
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            try
            {
                await connection.ExecuteAsync("sp_limpiar_notificaciones_antiguas", commandType: CommandType.StoredProcedure);
                return Ok("✅ Notificaciones antiguas limpiadas correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }
    }
}
