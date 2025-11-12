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
    public class EspaciosEstudioController : ControllerBase
    {
        private readonly ModelContext _context;
        private readonly IConfiguration _config;

        public EspaciosEstudioController(ModelContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost]
        public async Task<IActionResult> CrearEspacioEstudio([FromBody] EspacioEstudioCrearDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var sql = @"INSERT INTO EspaciosEstudio (sala_id, nombre, estado) 
                    VALUES (:salaId, :nombre, 'DISPONIBLE') 
                    RETURNING id_espacio INTO :idEspacio";

            var parameters = new OracleDynamicParameters();
            parameters.Add("salaId", dto.SalaId);
            parameters.Add("nombre", dto.Nombre);
            parameters.Add("idEspacio", dbType: OracleMappingType.Decimal, direction: ParameterDirection.Output);

            try
            {
                await connection.ExecuteAsync(sql, parameters);

                var idEspacio = parameters.Get<decimal>("idEspacio");
                return Ok(new
                {
                    Message = "Espacio de estudio creado correctamente.",
                    IdEspacio = idEspacio
                });
            }
            catch (OracleException ex)
            {
                return BadRequest($" Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarEspacioEstudio(decimal id, [FromBody] EspacioEstudioActualizarDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var sql = @"UPDATE EspaciosEstudio 
                    SET nombre = :nombre, estado = :estado 
                    WHERE id_espacio = :id";

            try
            {
                var result = await connection.ExecuteAsync(sql, new
                {
                    id,
                    dto.Nombre,
                    dto.Estado
                });

                if (result == 0)
                    return NotFound(" Espacio de estudio no encontrado.");

                return Ok(" Espacio de estudio actualizado correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($" Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ListarEspaciosEstudio()
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var sql = @"SELECT 
                    e.id_espacio as IdEspacio,
                    e.sala_id as SalaId,
                    e.nombre as Nombre,
                    e.estado as Estado,
                    s.nombre as SalaNombre 
                FROM EspaciosEstudio e 
                JOIN Salas s ON e.sala_id = s.id_sala 
                ORDER BY e.nombre";

            try
            {
                var espacios = await connection.QueryAsync<EspacioEstudioDto>(sql);
                return Ok(espacios);
            }
            catch (OracleException ex)
            {
                return BadRequest($"Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ OBTENER ESPACIO POR ID
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerEspacioEstudio(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var sql = @"SELECT 
                    e.id_espacio as IdEspacio,
                    e.sala_id as SalaId,
                    e.nombre as Nombre,
                    e.estado as Estado,
                    s.nombre as SalaNombre 
                FROM EspaciosEstudio e 
                JOIN Salas s ON e.sala_id = s.id_sala 
                WHERE e.id_espacio = :id";

            try
            {
                var espacio = await connection.QueryFirstOrDefaultAsync<EspacioEstudioDto>(sql, new { id });

                if (espacio == null)
                    return NotFound(" Espacio de estudio no encontrado.");

                return Ok(espacio);
            }
            catch (OracleException ex)
            {
                return BadRequest($" Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarEspacioEstudio(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);


            var sqlCheck = "SELECT COUNT(*) FROM ReservasEspacios WHERE espacio_id = :id";
            var sqlDelete = "DELETE FROM EspaciosEstudio WHERE id_espacio = :id";

            try
            {
                var tieneReservas = await connection.ExecuteScalarAsync<int>(sqlCheck, new { id });

                if (tieneReservas > 0)
                    return BadRequest(" No se puede eliminar el espacio porque tiene reservas asociadas.");

                var result = await connection.ExecuteAsync(sqlDelete, new { id });

                if (result == 0)
                    return NotFound(" Espacio de estudio no encontrado.");

                return Ok(" Espacio de estudio eliminado correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        [HttpGet("disponibles")]
        public async Task<IActionResult> BuscarEspaciosDisponibles()
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var sql = @"SELECT e.id_espacio as IdEspacio,
                    e.sala_id as SalaId,
                    e.nombre as Nombre,
                    e.estado as Estado,
                    s.nombre as SalaNombre  
                    FROM EspaciosEstudio e 
                    JOIN Salas s ON e.sala_id = s.id_sala 
                    WHERE e.estado = 'DISPONIBLE' 
                    ORDER BY e.nombre";

            try
            {
                var espacios = await connection.QueryAsync<EspacioEstudioDto>(sql);
                return Ok(espacios);
            }
            catch (OracleException ex)
            {
                return BadRequest($" Error Oracle ({ex.Number}): {ex.Message}");
            }
        }
    }
}
