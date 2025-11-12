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
    public class SancionesController : ControllerBase
    {
        private readonly ModelContext _context;
        private readonly IConfiguration _config;

        public SancionesController(ModelContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpGet]
        public async Task<IActionResult> BuscarSanciones(string? criterio = null, string? valor = null)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_criterio", criterio);
            parameters.Add("p_valor", valor);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var sancionesRows = await connection.QueryAsync<dynamic>(
                    "sp_buscar_sanciones",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var sanciones = sancionesRows.Select(row => new SancionDto
                {
                    IdSancion = row.ID_SANCION,
                    PersonaId = row.PERSONA_ID,
                    Motivo = row.MOTIVO,
                    FechaInicio = row.FECHA_INICIO,
                    FechaFin = row.FECHA_FIN,
                    Nombre = row.NOMBRE,
                    Apellido = row.APELLIDO,
                    Carnet = row.CARNET,
                    Tipo = row.TIPO,
                    EstadoSancion = row.ESTADO_SANCION
                }).ToList();

                return Ok(sanciones);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }
    }
}
