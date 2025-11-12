using AutoMapper;
using BibliotecaEscolarB.Dtos;
using BibliotecaEscolarB.Model;

namespace BibliotecaEscolarB.Mapper
{
    public class LibroMapper:Profile
    {
        public LibroMapper()
        {
            CreateMap<Libro, LibroDto>();
            CreateMap<LibroRegistrarDto, Libro>();
            CreateMap<LibroActualizarDto, Libro>();
            CreateMap<LibroDetalleDto, Libro>();
            CreateMap<AutorDto, Autore>();
            CreateMap<CategoriaDto, Categoria>();
            CreateMap<LocalizacionDto, Localizacionlibro>();
            CreateMap<EjemplarDto, Ejemplare>();
            CreateMap<LocalizacionAsignarDto, Localizacionlibro>();

            CreateMap<Estanteria, EstanteriaDto>();
            CreateMap<EstanteriaCrearDto, Estanteria>();
            CreateMap<EspacioEstudioActualizarDto, Estanteria>();

           
        }
    }
}
