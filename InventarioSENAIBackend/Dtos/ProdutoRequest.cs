
namespace InventarioSENAIBackend.Dtos
{
    public class ProdutoRequest
    {
        public int IdUsuario { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public string Categoria { get; set; } = string.Empty;

        public decimal QuantidadeTotal { get; set; }

        public decimal QuantidadeDisponivel { get; set; }

        public decimal EstoqueMinimo { get; set; }

        public string TipoControle { get; set; } = "Retornavel";

        public string UnidadeMedida { get; set; } = "Unidade";

        public string EstadoConservacao { get; set; } = string.Empty;

        public string CodigoQR { get; set; } = string.Empty;

        public string CodigoSala { get; set; } = string.Empty;
    }
}
