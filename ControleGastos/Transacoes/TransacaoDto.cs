using System.ComponentModel.DataAnnotations;

namespace ControleGastos.Transacoes
{
    public class TransacaoRequestDto
    {
        [Required(ErrorMessage = "A descrição é obrigatória.")]
        [StringLength(200, ErrorMessage = "A descrição não pode passar de 200 caracteres.")]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "O valor é obrigatório.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
        public decimal Valor { get; set; }

        [Required(ErrorMessage = "O tipo da transação é obrigatório.")]
        [RegularExpression("^(Receita|Despesa)$", ErrorMessage = "O tipo deve ser 'Receita' ou 'Despesa'.")]
        public string Tipo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O ID da pessoa é obrigatório.")]
        public int PessoaId { get; set; }
    }

    public class TransacaoResponseDto
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public int PessoaId { get; set; }
    }
}
