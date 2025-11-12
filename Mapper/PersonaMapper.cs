using AutoMapper;
using BibliotecaEscolarB.Dtos;
using BibliotecaEscolarB.Model;

namespace BibliotecaEscolarB.Mapper
{
    public class PersonaMapper : Profile
    {
        public PersonaMapper()
        {
            CreateMap<Persona, PersonaDto>();
            CreateMap<PersonaRegistrarDto, Persona>();
            CreateMap<PersonaActualizarDto, Persona>();
        }
    }
}
