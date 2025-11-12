namespace BibliotecaEscolarB.Dtos
{
    public class RegistrarLibroRequest
    {
       
            public string Titulo { get; set; }
            public string EditorialNombre { get; set; }
            public string EditorialPais { get; set; }
            public int AnioPublicacion { get; set; }
            public string CategoriasCsv { get; set; }
            public string AutoresCsv { get; set; }
            public int NumEjemplares { get; set; } = 1;
            public string CodigoPrefijo { get; set; } = "LIB";
        }

        public class RegistrarPersonaRequest
        {
            public string Nombre { get; set; }
            public string Apellido { get; set; }
            public string Tipo { get; set; }
            public string Carnet { get; set; }
            public string GradoDepartamento { get; set; }
        }

        public class RegistrarPrestamoRequest
        {
            public int UsuarioId { get; set; }
            public int PersonaId { get; set; }
            public int EjemplarId { get; set; }
            public int Dias { get; set; }
        }

        public class EstanteriaRequest
        {
            public string CodigoEstanteria { get; set; }
            public string Pasillo { get; set; }
            public string Descripcion { get; set; }
        }

        public class LocalizacionRequest
        {
            public int LibroId { get; set; }
            public string CodigoEstanteria { get; set; }
            public string Seccion { get; set; }
            public int Nivel { get; set; }
            public string Posicion { get; set; }
        }

        public class EventoRequest
        {
            public string Nombre { get; set; }
            public DateTime Fecha { get; set; }
            public int SalaId { get; set; }
        }

        // Clases para resultados de funciones
        public class ResumenAlertas
        {
            public int Hoy { get; set; }
            public int Manana { get; set; }
            public int Vencidos { get; set; }
            public int Prox3 { get; set; }
        }

        public class ConteoEstanteria
        {
            public int IdEstanteria { get; set; }
            public string CodigoEstanteria { get; set; }
            public string Pasillo { get; set; }
            public int LibrosLocalizados { get; set; }
        }
    
}
