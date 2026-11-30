
namespace InventarioSENAIBackend.Dtos
{
    public class DevolucaoRequest
    {
        public int IdEmprestimo { get; set; }

        public int IdUsuarioConferente { get; set; }

        public decimal QuantidadeBoa { get; set; }

        public decimal QuantidadeDanificada { get; set; }

        public decimal QuantidadeConsumida { get; set; }

        public bool ComponentesConferidos { get; set; }

        public string Observacoes { get; set; } = string.Empty;
    }
}
