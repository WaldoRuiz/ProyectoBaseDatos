using AutoMapper;
using BibliotecaEscolarB.Dtos;
using BibliotecaEscolarB.Model;
using Dapper;
using Dapper.Oracle;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Data.SqlClient;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BibliotecaEscolarB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonasController : ControllerBase
    {
        
        private readonly ModelContext _context;
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;

        public PersonasController(ModelContext context, IConfiguration config, IMapper mapper)
        {
            _context = context;
            _config = config;
            _mapper = mapper;
        }

        // ✅ Crear persona
        [HttpPost]
        public async Task<IActionResult> CrearPersona([FromBody] PersonaRegistrarDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_nombre", dto.Nombre);
            parameters.Add("p_apellido", dto.Apellido);
            parameters.Add("p_tipo", dto.Tipo);
            parameters.Add("p_carnet", dto.Carnet);
            parameters.Add("p_grado_departamento", dto.GradoDepartamento);

            try
            {
                await connection.ExecuteAsync("sp_registrar_persona", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Persona registrada correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ Actualizar persona
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarPersona(decimal id, [FromBody] PersonaActualizarDto dto)
        {
            // Validar que el ID de la ruta coincida con el DTO
            if (id != dto.IdPersona)
            {
                return BadRequest("El ID de la ruta no coincide con el ID de la persona.");
            }

            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_persona", id);
            parameters.Add("p_nombre", dto.Nombre);
            parameters.Add("p_apellido", dto.Apellido);
            parameters.Add("p_carnet", dto.Carnet);
            parameters.Add("p_grado_departamento", dto.GradoDepartamento);
            parameters.Add("p_tipo", dto.Tipo);

            try
            {
                await connection.ExecuteAsync("sp_actualizar_persona", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Persona actualizada correctamente.");
            }
            catch (OracleException ex) when (ex.Number == 20101)
            {
                return BadRequest($"❌ Error: Tipo inválido. Use Estudiante o Profesor.");
            }
            catch (OracleException ex) when (ex.Number == 20102)
            {
                return BadRequest($"❌ Error: El carnet '{dto.Carnet}' ya está registrado en otra persona.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"❌ Error interno: {ex.Message}");
            }
        }

        // ✅ Desactivar persona
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarPersona(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_persona", id);

            try
            {
                await connection.ExecuteAsync("sp_eliminar_persona", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Persona desactivada correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ Buscar personas
        [HttpGet]
        public async Task<IActionResult> BuscarPersonas(string? criterio = null, string? valor = null)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_criterio", criterio);
            parameters.Add("p_valor", valor);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var personas = await connection.QueryAsync<Persona>(
                    "sp_buscar_personas",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var personasDto = _mapper.Map<IEnumerable<PersonaDto>>(personas);
                return Ok(personasDto);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }
    }
}
