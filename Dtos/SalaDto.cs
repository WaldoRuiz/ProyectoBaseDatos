namespace BibliotecaEscolarB.Dtos
{
    public class SalaDto
    {
        public decimal IdSala { get; set; }
        public string? Nombre { get; set; }
        public decimal? Capacidad { get; set; }
    }
    public class SalaCrearDto
    {
        public string Nombre { get; set; } = null!;
        public decimal Capacidad { get; set; }
    }
    public class SalaActualizarDto
    {
        public decimal IdSala { get; set; }
        public string Nombre { get; set; } = null!;
        public decimal Capacidad { get; set; }
    }
}
