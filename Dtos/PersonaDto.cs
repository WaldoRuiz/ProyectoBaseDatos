namespace BibliotecaEscolarB.Dtos
{
    public class PersonaDto
    {
        public decimal IdPersona { get; set; }
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string Tipo { get; set; } = null!;
        public string Carnet { get; set; } = null!;
        public string? GradoDepartamento { get; set; }
        public bool? Activo { get; set; }
    }

    public class PersonaRegistrarDto
    {
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string Tipo { get; set; } = null!;
        public string Carnet { get; set; } = null!;
        public string? GradoDepartamento { get; set; }
    }

    public class PersonaActualizarDto
    {
        public decimal IdPersona { get; set; }
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string? Tipo { get; set; }
        public string? Carnet { get; set; }
        public string? GradoDepartamento { get; set; }
    }
}
