using AutoMapper;
using BibliotecaEscolarB.Dtos;
using BibliotecaEscolarB.Model;
using Dapper;
using Dapper.Oracle;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace BibliotecaEscolarB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibrosController : ControllerBase
    {
        private readonly ModelContext _context;
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;

        public LibrosController(ModelContext context, IConfiguration config, IMapper mapper)
        {
            _context = context;
            _config = config;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> CrearLibro([FromBody] LibroRegistrarDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_titulo", dto.Titulo);
            parameters.Add("p_editorial_nombre", dto.EditorialNombre);
            parameters.Add("p_editorial_pais", dto.EditorialPais);
            parameters.Add("p_anio_publicacion", dto.AnioPublicacion);
            parameters.Add("p_categorias_csv", dto.CategoriasCsv);
            parameters.Add("p_categorias_desc_csv", dto.CategoriasDescCsv ?? ""); 
            parameters.Add("p_autores_csv", dto.AutoresCsv);
            parameters.Add("p_nacionalidades_csv", dto.NacionalidadesCsv ?? ""); 
            parameters.Add("p_num_ejemplares", dto.NumEjemplares);
            parameters.Add("p_codigo_prefijo", dto.CodigoPrefijo);
            parameters.Add("p_id_libro", dbType: OracleMappingType.Decimal, direction: ParameterDirection.Output);

            try
            {
                await connection.ExecuteAsync("sp_registrar_libro_completo", parameters, commandType: CommandType.StoredProcedure);

                var idLibro = parameters.Get<decimal>("p_id_libro");
                return Ok(new
                {
                    Message = " Libro registrado correctamente.",
                    IdLibro = idLibro
                });
            }
            catch (OracleException ex)
            {
                return BadRequest($" Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarLibro(decimal id, [FromBody] LibroActualizarDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_libro", id);
            parameters.Add("p_titulo", dto.Titulo);
            parameters.Add("p_editorial_nombre", dto.EditorialNombre);
            parameters.Add("p_editorial_pais", dto.EditorialPais);
            parameters.Add("p_anio_publicacion", dto.AnioPublicacion);
            parameters.Add("p_categorias_csv", dto.CategoriasCsv);
            parameters.Add("p_categorias_desc_csv", dto.CategoriasDescCsv ?? ""); 
            parameters.Add("p_autores_csv", dto.AutoresCsv);
            parameters.Add("p_nacionalidades_csv", dto.NacionalidadesCsv ?? ""); 

            try
            {
                await connection.ExecuteAsync("sp_actualizar_libro_completo", parameters, commandType: CommandType.StoredProcedure);
                return Ok(" Libro actualizado correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($" Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarLibro(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_libro", id);

            try
            {
                await connection.ExecuteAsync("sp_eliminar_libro", parameters, commandType: CommandType.StoredProcedure);
                return Ok(" Libro eliminado correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        
        [HttpGet]
        public async Task<IActionResult> BuscarLibros(string? criterio = null, string? valor = null)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_criterio", criterio);
            parameters.Add("p_valor", valor);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var librosRows = await connection.QueryAsync<dynamic>(
                    "sp_buscar_libros",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var libros = librosRows.Select(row => new LibroDto
                {
                    IdLibro = row.ID_LIBRO,
                    Titulo = row.TITULO,
                    EditorialId = row.EDITORIAL_ID,
                    AñoPublicacion = row.AÑO_PUBLICACION,
                    Activo = row.ACTIVO == 1,
                    EditorialNombre = row.EDITORIAL
                }).ToList();

                return Ok(libros);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> ObtenerDetalleLibro(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_libro", id);
            parameters.Add("p_libro", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);
            parameters.Add("p_autores", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);
            parameters.Add("p_categorias", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);
            parameters.Add("p_ejemplares", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);
            parameters.Add("p_localizacion", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                using var multi = await connection.QueryMultipleAsync(
                    "sp_mostrar_libro_detalle",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var libroRow = await multi.ReadFirstOrDefaultAsync<dynamic>();
                var libro = new LibroDetalleDto
                {
                    IdLibro = libroRow?.ID_LIBRO ?? 0,
                    Titulo = libroRow?.TITULO ?? string.Empty,
                    AñoPublicacion = libroRow?.AÑO_PUBLICACION ?? libroRow?.ANIO_PUBLICACION, 
                    EditorialId = libroRow?.EDITORIAL_ID,
                    Editorial = libroRow?.EDITORIAL,
                    Activo = libroRow?.ACTIVO == 1
                };

                var autoresRows = await multi.ReadAsync<dynamic>();
                var autores = autoresRows.Select(a => new AutorDto
                {
                    IdAutor = a?.ID_AUTOR ?? 0,
                    Nombre = a?.NOMBRE,
                    Nacionalidad = a?.NACIONALIDAD
                }).ToList();

                var categoriasRows = await multi.ReadAsync<dynamic>();
                var categorias = categoriasRows.Select(c => new CategoriaDto
                {
                    IdCategoria = c?.ID_CATEGORIA ?? 0,
                    Nombre = c?.NOMBRE,
                    Descripcion = c?.DESCRIPCION
                }).ToList();

                var ejemplaresRows = await multi.ReadAsync<dynamic>();
                var ejemplares = ejemplaresRows.Select(e => new EjemplarDto
                {
                    IdEjemplar = e?.ID_EJEMPLAR ?? 0,
                    CodigoBarras = e?.CODIGO_BARRAS,
                    NumeroEjemplar = e?.NUMERO_EJEMPLAR,
                    Estado = e?.ESTADO,
                    Activo = e?.ACTIVO == 1
                }).ToList();

                var localizacionRow = await multi.ReadFirstOrDefaultAsync<dynamic>();
                var localizacion = localizacionRow != null ? new LocalizacionDto
                {
                    IdLocalizacion = localizacionRow.ID_LOCALIZACION,
                    LibroId = localizacionRow.LIBRO_ID,
                    EstanteriaId = localizacionRow.ESTANTERIA_ID,
                    Seccion = localizacionRow.SECCION,
                    Nivel = localizacionRow.NIVEL,
                    Posicion = localizacionRow.POSICION
                } : null;

                var resultado = new
                {
                    Libro = libro,
                    Autores = autores,
                    Categorias = categorias,
                    Ejemplares = ejemplares,
                    Localizacion = localizacion
                };

                return Ok(resultado);
            }
            catch (OracleException ex)
            {
                return BadRequest($" Error Oracle ({ex.Number}): {ex.Message}");
            }
            catch (Exception ex)
            {
                return BadRequest($" Error: {ex.Message}");
            }
        }

 
        [HttpPost("{id}/localizacion")]
        public async Task<IActionResult> AsignarLocalizacion(decimal id, [FromBody] LocalizacionAsignarDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_libro_id", id);
            parameters.Add("p_codigo_estanteria", dto.CodigoEstanteria);
            parameters.Add("p_seccion", dto.Seccion);
            parameters.Add("p_nivel", dto.Nivel);
            parameters.Add("p_posicion", dto.Posicion);

            try
            {
                await connection.ExecuteAsync("sp_asignar_localizacion_libro", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Localización asignada correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        [HttpDelete("{id}/fisico")]
        public async Task<IActionResult> EliminarLibroFisico(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_libro", id);

            try
            {
                await connection.ExecuteAsync("sp_eliminar_libro_fisico", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Libro eliminado físicamente correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }


        [HttpGet("{id}/localizacion")]
        public async Task<IActionResult> ObtenerLocalizacionLibro(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_libro_id", id);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var localizacion = await connection.QueryFirstOrDefaultAsync<LocalizacionDto>(
                    "sp_mostrar_localizacion_libro",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return Ok(localizacion);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        [HttpDelete("{id}/localizacion")]
        public async Task<IActionResult> QuitarLocalizacionLibro(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_libro_id", id);

            try
            {
                await connection.ExecuteAsync("sp_quitar_localizacion_libro", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Localización quitada correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }


        [HttpGet("estanteria/{codigoEstanteria}")]
        public async Task<IActionResult> ListarLibrosPorEstanteria(string codigoEstanteria)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_codigo_estanteria", codigoEstanteria);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var librosRows = await connection.QueryAsync<dynamic>(
                    "sp_listar_libros_por_estanteria",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var libros = librosRows.Select(row => new LibroEstanteriaDto
                {
                    IdLibro = row.ID_LIBRO,
                    Titulo = row.TITULO,
                    AnioPublicacion = row.ANIO_PUBLICACION ?? row.AÑO_PUBLICACION,
                    IdEjemplar = row.ID_EJEMPLAR,
                    CodigoBarras = row.CODIGO_BARRAS,
                    Estado = row.ESTADO,
                    CodigoEstanteria = row.CODIGO_ESTANTERIA,
                    Seccion = row.SECCION,
                    Nivel = row.NIVEL,
                    Posicion = row.POSICION
                }).ToList();

                return Ok(libros);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

     
        [HttpGet("dashboard/conteo-estanterias")]
        public async Task<IActionResult> ConteoLibrosPorEstanteria()
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var conteoRows = await connection.QueryAsync<dynamic>(
                    "sp_conteo_libros_por_estanteria",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var conteo = conteoRows.Select(row => new ConteoEstanteriaDto
                {
                    IdEstanteria = row.ID_ESTANTERIA,
                    CodigoEstanteria = row.CODIGO_ESTANTERIA,
                    Pasillo = row.PASILLO,
                    LibrosLocalizados = row.LIBROS_LOCALIZADOS
                }).ToList();

                return Ok(conteo);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }
    }
}
