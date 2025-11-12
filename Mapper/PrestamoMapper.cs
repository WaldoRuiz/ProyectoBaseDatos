using AutoMapper;
using BibliotecaEscolarB.Dtos;
using BibliotecaEscolarB.Model;

namespace BibliotecaEscolarB.Mapper
{
    public class PrestamoMapper: Profile
    {
        public PrestamoMapper()
        {
            CreateMap<Prestamo, PrestamoDto>();
            CreateMap<PrestamoRegistrarDto, Prestamo>();
            CreateMap<PrestamoRenovarDto, Prestamo>();
            CreateMap<Sancione, SancionDto>();
            CreateMap<Multa, MultaDto>();
            CreateMap<AlertaPrestamoDto, Prestamo>();

            CreateMap<Estanteria, EstanteriaDto>();
            CreateMap<EstanteriaCrearDto, Estanteria>();
            CreateMap<EspacioEstudioActualizarDto, Estanteria>();

            //Pagos
            CreateMap<Pago, PagoDto>();

        }
    }
}
