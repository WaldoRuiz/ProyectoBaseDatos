using AutoMapper;
using BibliotecaEscolarB.Dtos;
using BibliotecaEscolarB.Model;

namespace BibliotecaEscolar.Mapper.RoleMapper
{
    public class UsuarioMapper : Profile
    {
        public UsuarioMapper()
        {
            CreateMap<Usuario, UsuarioDto>()
                .ForMember(dest => dest.RolNombre, opt => opt.MapFrom(src => src.Rol != null ? src.Rol.Nombre : null));

            CreateMap<CrearUsuarioDto, Usuario>()
                .ForMember(dest => dest.IdUsuario, opt => opt.Ignore()) 
                .ForMember(dest => dest.RolId, opt => opt.Ignore()) 
                .ForMember(dest => dest.Rol, opt => opt.Ignore()) 
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password))
                .ForMember(dest => dest.Activo, opt => opt.MapFrom(src => src.Activo ?? true));

            CreateMap<Usuario, CrearUsuarioDto>()
                .ForMember(dest => dest.Password, opt => opt.Ignore()) 
                .ForMember(dest => dest.RolNombre, opt => opt.MapFrom(src => src.Rol != null ? src.Rol.Nombre : null));
            

            CreateMap<ModificarUsuarioDto, Usuario>()
                .ForMember(dest => dest.RolId, opt => opt.Ignore())
                .ForMember(dest => dest.Rol, opt => opt.Ignore()) 
                .ForMember(dest => dest.Password, opt => opt.Ignore());

            CreateMap<Usuario, LoginResponseDto>().ReverseMap();
        }
    }
}