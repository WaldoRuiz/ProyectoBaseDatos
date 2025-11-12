using AutoMapper;
using BibliotecaEscolarB.Dtos;
using BibliotecaEscolarB.Model;

namespace BibliotecaEscolarB.Mapper
{
    public class EventoMapper : Profile
    {
        public EventoMapper()
        {

            // Eventos
            CreateMap<Evento, EventosDto>();
            CreateMap<EventoCrearDto, Evento>();
            CreateMap<EventoActualizarDto, Evento>();

            // ASISTENTES EVENTOS
            CreateMap<Asistentesevento, AsistenteDto>();
            CreateMap<AsistenteEventoDto, Asistentesevento>();

            // MAPPINGS PARA REPORTES AFORO
            CreateMap<ReporteAforoDto, ReporteAforoDto>();

        
            // MAPPINGS PARA RESERVAS DE ESPACIOS
           
            CreateMap<Reservasespacio, ReservaEspacioDto>();
            CreateMap<ReservaEspacioCrearDto, Reservasespacio>();

            // Espacios de estudio
            CreateMap<Espaciosestudio, EspacioEstudioDto>();
            CreateMap<EspacioEstudioCrearDto, Espaciosestudio>();
            CreateMap<EspacioEstudioActualizarDto, Espaciosestudio>();

           
            // MAPPINGS PARA OCUPACIÓN ESPACIOS

            //Salas
            CreateMap<SalaCrearDto, Sala>();
            CreateMap<SalaActualizarDto, Sala>();
            CreateMap<Sala, SalaDto>();

            // MAPPINGS PARA PROVEEDORES
 
            CreateMap<Proveedore, ProveedorDto>();
            CreateMap<ProveedorCrearDto, Proveedore>();
            CreateMap<ProveedorActualizarDto, Proveedore>();

            
            // MAPPINGS PARA PEDIDOS
            CreateMap<Pedido, PedidoDto>();
            CreateMap<PedidoCrearDto, Pedido>();
            CreateMap<PedidoActualizarDto, Pedido>();

            // MAPPINGS PARA DETALLES DE PEDIDOS
            CreateMap<Detallespedido, DetallePedidoDto>();
            CreateMap<DetallePedidoCrearDto, Detallespedido>();
            CreateMap<DetallePedidoActualizarDto, Detallespedido>();


            // MAPPINGS PARA MATERIALES DIGITALES
  
            CreateMap<Materialesdigitale, MaterialDigitalDto>();
            CreateMap<MaterialDigitalCrearDto, Materialesdigitale>();
            CreateMap<MaterialDigitalActualizarDto, Materialesdigitale>();

 
            // MAPPINGS PARA PRÉSTAMOS DIGITALES

            CreateMap<Prestamosdigitale, PrestamoDigitalDto>();
            CreateMap<PrestamoDigitalRegistrarDto, Prestamosdigitale>();

      
            // MAPPINGS PARA NOTIFICACIONES
            CreateMap<Notificacione, NotificacionDto>();
            CreateMap<NotificacionCrearDto, Notificacione>();
        }
    }
}
