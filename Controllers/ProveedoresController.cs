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
    public class ProveedoresController : ControllerBase
    {
        private readonly ModelContext _context;
        private readonly IConfiguration _config;

        public ProveedoresController(ModelContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // ✅ CREAR PROVEEDOR
        [HttpPost]
        public async Task<IActionResult> CrearProveedor([FromBody] ProveedorCrearDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_nombre", dto.Nombre);
            parameters.Add("p_contacto", dto.Contacto);
            parameters.Add("p_id_prov", dbType: OracleMappingType.Decimal, direction: ParameterDirection.Output);

            try
            {
                await connection.ExecuteAsync("sp_insertar_proveedor", parameters, commandType: CommandType.StoredProcedure);

                var idProveedor = parameters.Get<decimal>("p_id_prov");
                return Ok(new
                {
                    Message = "✅ Proveedor creado correctamente.",
                    IdProveedor = idProveedor
                });
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ ACTUALIZAR PROVEEDOR
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarProveedor(decimal id, [FromBody] ProveedorActualizarDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_proveedor", id);
            parameters.Add("p_nombre", dto.Nombre);
            parameters.Add("p_contacto", dto.Contacto);
            parameters.Add("p_activo", dto.Activo);

            try
            {
                await connection.ExecuteAsync("sp_actualizar_proveedor", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Proveedor actualizado correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ BUSCAR PROVEEDORES
        [HttpGet]
        public async Task<IActionResult> BuscarProveedores(string? criterio = null, string? valor = null)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_criterio", criterio);
            parameters.Add("p_valor", valor);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var proveedores = await connection.QueryAsync<ProveedorDto>(
                    "sp_buscar_proveedores",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return Ok(proveedores);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }
    }
}
