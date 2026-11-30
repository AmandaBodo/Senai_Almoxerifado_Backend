
namespace InventarioSENAIBackend.Dtos
{
    public class ProfessorSalaRequest
    {
        public int IdUsuario { get; set; }
        public int IdSala { get; set; }
        public int IdUsuarioSolicitante { get; set; }
        public bool EhResponsavelPrincipal { get; set; }
    }
}
