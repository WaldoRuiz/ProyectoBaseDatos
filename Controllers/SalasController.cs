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
    public class SalasController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;

        public SalasController(IConfiguration config, IMapper mapper)
        {
            _config = config;
            _mapper = mapper;
        }

        // ✅ OBTENER TODAS LAS SALAS
        [HttpGet]
        public async Task<IActionResult> ListarSalas()
        {
            using var connection = new OracleConnection(_config.GetConnectionString("DefaultConnection"));

            var sql = @"SELECT id_sala as IdSala, nombre as Nombre, capacidad as Capacidad 
                    FROM Salas ORDER BY nombre";

            var salas = await connection.QueryAsync<Sala>(sql);
            return Ok(_mapper.Map<IEnumerable<SalaDto>>(salas));
        }

        // ✅ OBTENER SALA POR ID
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerSala(decimal id)
        {
            using var connection = new OracleConnection(_config.GetConnectionString("DefaultConnection"));

            var sql = @"SELECT id_sala as IdSala, nombre as Nombre, capacidad as Capacidad 
                    FROM Salas WHERE id_sala = :id";

            var sala = await connection.QueryFirstOrDefaultAsync<Sala>(sql, new { id });
            return sala == null ? NotFound("⚠️ Sala no encontrada.") : Ok(_mapper.Map<SalaDto>(sala));
        }

        // ✅ CREAR SALA
        [HttpPost]
        public async Task<IActionResult> CrearSala([FromBody] SalaCrearDto dto)
        {
            using var connection = new OracleConnection(_config.GetConnectionString("DefaultConnection"));

            var sql = @"INSERT INTO Salas (nombre, capacidad) 
                    VALUES (:nombre, :capacidad) 
                    RETURNING id_sala INTO :idSala";

            var parameters = new OracleDynamicParameters();
            parameters.Add("nombre", dto.Nombre);
            parameters.Add("capacidad", dto.Capacidad);
            parameters.Add("idSala", dbType: OracleMappingType.Decimal, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(sql, parameters);

            return Ok(new
            {
                Message = "✅ Sala creada correctamente.",
                IdSala = parameters.Get<decimal>("idSala")
            });
        }

        // ✅ ACTUALIZAR SALA
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarSala(decimal id, [FromBody] SalaActualizarDto dto)
        {
            using var connection = new OracleConnection(_config.GetConnectionString("DefaultConnection"));

            var sql = @"UPDATE Salas SET nombre = :nombre, capacidad = :capacidad 
                    WHERE id_sala = :id";

            var result = await connection.ExecuteAsync(sql, new { id, dto.Nombre, dto.Capacidad });
            return result == 0 ? NotFound("⚠️ Sala no encontrada.") : Ok("✅ Sala actualizada correctamente.");
        }

        // ✅ ELIMINAR SALA
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarSala(decimal id)
        {
            using var connection = new OracleConnection(_config.GetConnectionString("DefaultConnection"));

            var tieneEspacios = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM EspaciosEstudio WHERE sala_id = :id", new { id });

            if (tieneEspacios > 0)
                return BadRequest("⚠️ No se puede eliminar la sala porque tiene espacios de estudio asociados.");

            var result = await connection.ExecuteAsync("DELETE FROM Salas WHERE id_sala = :id", new { id });
            return result == 0 ? NotFound("⚠️ Sala no encontrada.") : Ok("✅ Sala eliminada correctamente.");
        }
    }
}
