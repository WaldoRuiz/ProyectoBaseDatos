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
    public class MaterialesDigitalesController : ControllerBase
    {
        private readonly ModelContext _context;
        private readonly IConfiguration _config;

        public MaterialesDigitalesController(ModelContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // ✅ CREAR MATERIAL DIGITAL
        [HttpPost]
        public async Task<IActionResult> CrearMaterialDigital([FromBody] MaterialDigitalCrearDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_titulo", dto.Titulo);
            parameters.Add("p_tipo", dto.Tipo);
            parameters.Add("p_url", dto.Url);
            parameters.Add("p_id_mat", dbType: OracleMappingType.Decimal, direction: ParameterDirection.Output);

            try
            {
                await connection.ExecuteAsync("sp_insertar_material_digital", parameters, commandType: CommandType.StoredProcedure);

                var idMaterial = parameters.Get<decimal>("p_id_mat");
                return Ok(new
                {
                    Message = "✅ Material digital creado correctamente.",
                    IdMaterial = idMaterial
                });
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ ACTUALIZAR MATERIAL DIGITAL
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarMaterialDigital(decimal id, [FromBody] MaterialDigitalActualizarDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_material", id);
            parameters.Add("p_titulo", dto.Titulo);
            parameters.Add("p_tipo", dto.Tipo);
            parameters.Add("p_url", dto.Url);
            parameters.Add("p_activo", dto.Activo);

            try
            {
                await connection.ExecuteAsync("sp_actualizar_material_digital", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Material digital actualizado correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ ELIMINAR MATERIAL DIGITAL
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarMaterialDigital(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_material", id);

            try
            {
                await connection.ExecuteAsync("sp_eliminar_material_digital", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Material digital eliminado correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ BUSCAR MATERIALES DIGITALES
        [HttpGet]
        public async Task<IActionResult> BuscarMaterialesDigitales(string? criterio = null, string? valor = null)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_criterio", criterio);
            parameters.Add("p_valor", valor);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var materiales = await connection.QueryAsync<MaterialDigitalDto>(
                    "sp_buscar_materiales_digitales",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return Ok(materiales);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }
    }
}
