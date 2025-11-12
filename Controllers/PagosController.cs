using BibliotecaEscolarB.Dtos;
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
    public class PagosController : ControllerBase
    {
        private readonly IConfiguration _config;

        public PagosController(IConfiguration config)
        {
            _config = config;
        }

        // ✅ 1. REGISTRAR PAGO COMPLETO
        [HttpPost]
        public async Task<IActionResult> RegistrarPago([FromBody] PagoCrearDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_multa_id", dto.MultaId);

            try
            {
                await connection.ExecuteAsync("sp_registrar_pago_completo", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Pago registrado correctamente.");
            }
            catch (OracleException ex) when (ex.Number == 20001)
            {
                return BadRequest("⚠️ No hay saldo pendiente para pagar.");
            }
            catch (OracleException ex) when (ex.Number == 20002)
            {
                return BadRequest("⚠️ La multa no existe.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ 2. OBTENER TODOS LOS PAGOS
        [HttpGet]
        public async Task<IActionResult> ObtenerPagos()
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var pagos = await connection.QueryAsync<PagoDto>(
                    "sp_obtener_todos_pagos",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return Ok(pagos);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ 3. CALCULAR PAGOS POR MES
        [HttpGet("pagos-por-mes")]
        public async Task<IActionResult> ObtenerPagosPorMes([FromQuery] int? anio = null)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_anio", anio ?? DateTime.Now.Year);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var pagosPorMes = await connection.QueryAsync<PagoMesDto>(
                    "sp_calcular_pagos_por_mes",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return Ok(pagosPorMes);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }
    }
}
