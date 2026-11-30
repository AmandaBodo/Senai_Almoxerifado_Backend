
namespace InventarioSENAIBackend.Models
{
    public class Devolucao
    {
        public int IdDevolucao { get; set; }

        public int IdEmprestimo { get; set; }

        public int IdUsuarioConferente { get; set; }

        public DateTime DataDevolucao { get; set; }

        public decimal QuantidadeBoa { get; set; }

        public decimal QuantidadeDanificada { get; set; }

        public decimal QuantidadeConsumida { get; set; }

        public bool ComponentesConferidos { get; set; }

        public string Observacoes { get; set; } = string.Empty;

        public Emprestimo? Emprestimo { get; set; }

        public Usuario? UsuarioConferente { get; set; }
    }
}
