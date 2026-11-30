
namespace InventarioSENAIBackend.Models
{
    public class Produto
    {
        public int IdProduto { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public string Categoria { get; set; } = string.Empty;

        public decimal QuantidadeTotal { get; set; }

        public decimal QuantidadeDisponivel { get; set; }

        public decimal QuantidadeDanificada { get; set; }

        public decimal QuantidadeConsumida { get; set; }

        public decimal EstoqueMinimo { get; set; }

        public string TipoControle { get; set; } = "Retornavel";

        public string UnidadeMedida { get; set; } = "Unidade";

        public string EstadoConservacao { get; set; } = string.Empty;

        public string CodigoQR { get; set; } = string.Empty;

        public int IdSala { get; set; }

        public DateTime DataCadastro { get; set; }

        public Sala? Sala { get; set; }
    }
}
