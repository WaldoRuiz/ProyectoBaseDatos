using BibliotecaEscolarB.Dtos;
using Dapper;
using Dapper.Oracle;
using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace BibliotecaEscolarB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrestamosDigitalesController : ControllerBase
    {
        private readonly IConfiguration _config;

        public PrestamosDigitalesController(IConfiguration config)
        {
            _config = config;
        }

        [HttpPost]
        public async Task<IActionResult> CrearPrestamo([FromBody] PrestamoDigitalRegistrarDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            try
            {
                // Usando parámetros simples sin OracleDynamicParameters
                var parameters = new
                {
                    p_persona_id = dto.PersonaId,
                    p_material_id = dto.MaterialId,
                    p_dias = dto.Dias,
                    p_id_prestamo = (decimal?)null // parámetro OUT
                };

                // Ejecutar con query directa
                var result = await connection.QueryAsync<decimal>(
                    "BEGIN sp_crear_prestamo_digital(:p_persona_id, :p_material_id, :p_dias, :p_id_prestamo); SELECT :p_id_prestamo FROM DUAL; END;",
                    parameters);

                var idPrestamo = result.FirstOrDefault();

                return Ok(new
                {
                    Mensaje = "✅ Préstamo digital creado",
                    IdPrestamoDigital = idPrestamo
                });
            }
            catch (OracleException ex) when (ex.Number == 30001)
            {
                return BadRequest("⚠️ La duración debe ser mayor a cero.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ RENOVAR PRÉSTAMO DIGITAL
        [HttpPut("renovar")]
        public async Task<IActionResult> RenovarPrestamo([FromBody] PrestamoDigitalRenovarDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_prestamo_digital", dto.IdPrestamoDigital);
            parameters.Add("p_dias_adicionales", dto.DiasAdicionales);

            try
            {
                await connection.ExecuteAsync("sp_renovar_prestamo_digital", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Préstamo renovado correctamente.");
            }
            catch (OracleException ex) when (ex.Number == 30002)
            {
                return BadRequest("⚠️ Los días adicionales deben ser mayores a cero.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ OBTENER TODOS LOS PRÉSTAMOS DIGITALES
        [HttpGet]
        public async Task<IActionResult> ObtenerPrestamos()
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var prestamos = await connection.QueryAsync<PrestamoDigitalDto>(
                    "sp_obtener_prestamos_digitales",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return Ok(prestamos);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ FINALIZAR PRÉSTAMO DIGITAL
        [HttpPut("finalizar/{id}")]
        public async Task<IActionResult> FinalizarPrestamo(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_prestamo_digital", id);

            try
            {
                await connection.ExecuteAsync("sp_finalizar_prestamo_digital", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Préstamo finalizado correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }
    }
}
