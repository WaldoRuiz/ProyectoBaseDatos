using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaEscolarB.Dtos
{
    public class EspacioEstudioDto
    {
        public decimal IdEspacio { get; set; }
        public decimal? SalaId { get; set; }
        public string? Nombre { get; set; }
        public string? Estado { get; set; }
        public string? SalaNombre { get; set; }
    }
    public class EspacioEstudioCrearDto
    {
        public decimal SalaId { get; set; }
        public string Nombre { get; set; } = null!;
    }

    public class EspacioEstudioActualizarDto
    {
        public decimal IdEspacio { get; set; }
        public string Nombre { get; set; } = null!;
        public string Estado { get; set; } = null!;
    }
}
