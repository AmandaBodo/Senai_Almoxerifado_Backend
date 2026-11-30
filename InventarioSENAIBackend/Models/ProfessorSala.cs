
namespace InventarioSENAIBackend.Models
{
    public class ProfessorSala
    {
        public int IdProfessorSala { get; set; }
        public int IdUsuario { get; set; }
        public int IdSala { get; set; }
        public bool EhResponsavelPrincipal { get; set; }
        public DateTime DataVinculo { get; set; } = DateTime.Now;
    }
}
