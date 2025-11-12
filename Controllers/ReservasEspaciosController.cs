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
    public class ReservasEspaciosController : ControllerBase
    {
        private readonly IConfiguration _config;

        public ReservasEspaciosController(IConfiguration config)
        {
            _config = config;
        }

        // ✅ CREAR RESERVA
        [HttpPost]
        public async Task<IActionResult> CrearReserva([FromBody] ReservaEspacioCrearDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_usuario_id", dto.UsuarioId);
            parameters.Add("p_persona_id", dto.PersonaId);
            parameters.Add("p_espacio_id", dto.EspacioId);
            parameters.Add("p_fecha_hora", dto.FechaHora);
            parameters.Add("p_id_reserva", dbType: OracleMappingType.Decimal, direction: ParameterDirection.Output);

            try
            {
                await connection.ExecuteAsync("sp_crear_reserva_espacio", parameters, commandType: CommandType.StoredProcedure);

                var idReserva = parameters.Get<decimal>("p_id_reserva");
                return Ok(new
                {
                    Mensaje = "✅ Espacio reservado correctamente.",
                    IdReserva = idReserva
                });
            }
            catch (OracleException ex) when (ex.Number == 20001)
            {
                return BadRequest("⚠️ El espacio ya está reservado en esa fecha y hora.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ OBTENER TODAS LAS RESERVAS
        [HttpGet]
        public async Task<IActionResult> ObtenerTodasReservas()
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var reservas = await connection.QueryAsync<ReservaEspacioDto>(
                    "sp_obtener_todas_reservas",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return Ok(reservas);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ BUSCAR RESERVAS POR ID O NOMBRE
        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarReservas([FromQuery] string? criterio = null, [FromQuery] string? valor = null)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_criterio", criterio);
            parameters.Add("p_valor", valor);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var reservas = await connection.QueryAsync<ReservaEspacioDto>(
                    "sp_buscar_reservas",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return Ok(reservas);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ CANCELAR RESERVA
        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelarReserva(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_reserva", id);

            try
            {
                await connection.ExecuteAsync("sp_cancelar_reserva_espacio", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Reserva cancelada correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }
    }
}
