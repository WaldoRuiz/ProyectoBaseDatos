using AutoMapper;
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
    public class EstanteriasController : ControllerBase
    {
        private readonly ModelContext _context;
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;

        public EstanteriasController(ModelContext context, IConfiguration config, IMapper mapper)
        {
            _context = context;
            _config = config;
            _mapper = mapper;
        }

       
        [HttpPost]
        public async Task<IActionResult> CrearEstanteria([FromBody] EstanteriaCrearDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_codigo_estanteria", dto.CodigoEstanteria);
            parameters.Add("p_pasillo", dto.Pasillo);
            parameters.Add("p_descripcion", dto.Descripcion);

            try
            {
                await connection.ExecuteAsync("sp_insertar_estanteria", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Estantería creada correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

      
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarEstanteria(decimal id, [FromBody] EstanteriaModificarDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_estanteria", id);
            parameters.Add("p_codigo_estanteria", dto.CodigoEstanteria);
            parameters.Add("p_pasillo", dto.Pasillo);
            parameters.Add("p_descripcion", dto.Descripcion);

            try
            {
                await connection.ExecuteAsync("sp_actualizar_estanteria", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Estantería actualizada correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        
        [HttpGet]
        public async Task<IActionResult> BuscarEstanterias(string? criterio = null, string? valor = null)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_criterio", criterio);
            parameters.Add("p_valor", valor);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var estanterias = await connection.QueryAsync<EstanteriaDto>(
                    "sp_buscar_estanterias",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return Ok(estanterias);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarEstanteria(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_estanteria", id);

            try
            {
                await connection.ExecuteAsync("sp_eliminar_estanteria", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Estantería eliminada correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }
    }
}
