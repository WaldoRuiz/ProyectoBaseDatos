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
    public class PedidosController : ControllerBase
    {
        private readonly ModelContext _context;
        private readonly IConfiguration _config;

        public PedidosController(ModelContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // ✅ CREAR PEDIDO
        [HttpPost]
        public async Task<IActionResult> CrearPedido([FromBody] PedidoCrearDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_proveedor_id", dto.ProveedorId);
            parameters.Add("p_fecha", dto.Fecha);
            parameters.Add("p_id_pedido", dbType: OracleMappingType.Decimal, direction: ParameterDirection.Output);

            try
            {
                await connection.ExecuteAsync("sp_crear_pedido", parameters, commandType: CommandType.StoredProcedure);

                var idPedido = parameters.Get<decimal>("p_id_pedido");
                return Ok(new
                {
                    Message = "✅ Pedido creado correctamente.",
                    IdPedido = idPedido
                });
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ ACTUALIZAR PEDIDO
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarPedido(decimal id, [FromBody] PedidoActualizarDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_pedido", id);
            parameters.Add("p_proveedor_id", dto.ProveedorId);
            parameters.Add("p_fecha", dto.Fecha);

            try
            {
                await connection.ExecuteAsync("sp_actualizar_pedido", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Pedido actualizado correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ BUSCAR PEDIDOS (CORREGIDO)
        [HttpGet]
        public async Task<IActionResult> BuscarPedidos(string? criterio = null, string? valor = null,
            DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_criterio", criterio);
            parameters.Add("p_valor", valor);
            parameters.Add("p_fi", fechaInicio);
            parameters.Add("p_ff", fechaFin);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var pedidosRows = await connection.QueryAsync<dynamic>(
                    "sp_buscar_pedidos",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                // ✅ SOLUCIÓN SIMPLE: Conversión directa
                var pedidos = pedidosRows.Select(row => new PedidoDto
                {
                    IdPedido = (decimal)row.ID_PEDIDO,
                    ProveedorId = (decimal?)row.PROVEEDOR_ID,
                    Fecha = (DateTime?)row.FECHA,
                    Total = (decimal?)row.TOTAL,
                    Proveedor = (string?)row.PROVEEDOR
                }).ToList();

                return Ok(pedidos);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ AGREGAR DETALLE PEDIDO
        [HttpPost("{id}/detalles")]
        public async Task<IActionResult> AgregarDetallePedido(decimal id, [FromBody] DetallePedidoCrearDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_pedido_id", id);
            parameters.Add("p_libro_id", dto.LibroId);
            parameters.Add("p_cantidad", dto.Cantidad);
            parameters.Add("p_precio", dto.Precio);
            parameters.Add("p_id_detalle", dbType: OracleMappingType.Decimal, direction: ParameterDirection.Output);

            try
            {
                await connection.ExecuteAsync("sp_agregar_detalle_pedido", parameters, commandType: CommandType.StoredProcedure);

                var idDetalle = parameters.Get<decimal>("p_id_detalle");
                return Ok(new
                {
                    Message = "✅ Detalle agregado correctamente.",
                    IdDetalle = idDetalle
                });
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ LISTAR DETALLES PEDIDO (CORREGIDO)
        [HttpGet("{id}/detalles")]
        public async Task<IActionResult> ListarDetallesPedido(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_pedido_id", id);
            parameters.Add("p_cursor", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

            try
            {
                var detallesRows = await connection.QueryAsync<dynamic>(
                    "sp_listar_detalles_pedido",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                // ✅ SOLUCIÓN SIMPLE: Conversión directa
                var detalles = detallesRows.Select(row => new DetallePedidoDto
                {
                    IdDetallePedido = (decimal)row.ID_DETALLE_PEDIDO,
                    PedidoId = (decimal?)row.PEDIDO_ID,
                    LibroId = (decimal?)row.LIBRO_ID,
                    Cantidad = (decimal?)row.CANTIDAD,
                    Precio = (decimal?)row.PRECIO,
                    Titulo = (string?)row.TITULO,
                    AnioPublicacion = (decimal?)row.ANIO_PUBLICACION,
                    Subtotal = (decimal?)row.SUBTOTAL
                }).ToList();

                return Ok(detalles);
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }  
        }

        // ✅ ACTUALIZAR DETALLE PEDIDO
        [HttpPut("detalles/{idDetalle}")]
        public async Task<IActionResult> ActualizarDetallePedido(decimal idDetalle, [FromBody] DetallePedidoActualizarDto dto)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_detalle", idDetalle);
            parameters.Add("p_cantidad", dto.Cantidad);
            parameters.Add("p_precio", dto.Precio);

            try
            {
                await connection.ExecuteAsync("sp_actualizar_detalle_pedido", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Detalle actualizado correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ ELIMINAR DETALLE PEDIDO
        [HttpDelete("detalles/{idDetalle}")]
        public async Task<IActionResult> EliminarDetallePedido(decimal idDetalle)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            var parameters = new OracleDynamicParameters();
            parameters.Add("p_id_detalle", idDetalle);

            try
            {
                await connection.ExecuteAsync("sp_eliminar_detalle_pedido", parameters, commandType: CommandType.StoredProcedure);
                return Ok("✅ Detalle eliminado correctamente.");
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }

        // ✅ TOTAL PEDIDO
        [HttpGet("{id}/total")]
        public async Task<IActionResult> ObtenerTotalPedido(decimal id)
        {
            var connectionString = _config.GetConnectionString("DefaultConnection");
            using var connection = new OracleConnection(connectionString);

            try
            {
                var total = await connection.QueryFirstOrDefaultAsync<decimal?>(
                    "SELECT fn_total_pedido(:id) FROM DUAL",
                    new { id });

                return Ok(new { Total = total });
            }
            catch (OracleException ex)
            {
                return BadRequest($"⚠️ Error Oracle ({ex.Number}): {ex.Message}");
            }
        }
    }
}
