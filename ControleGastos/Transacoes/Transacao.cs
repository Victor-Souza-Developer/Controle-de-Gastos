namespace ControleGastos.Transacoes
{
    public class Transacao
    {
        // Identificador único
        public int Id { get; set; }

        // Descrição da transação
        public string Descricao { get; set; } = string.Empty;

        // Valor da transação
        public decimal Valor { get; set; }

        // Receita ou Despesa
        public string Tipo { get; set; } = string.Empty;

        // Pessoa responsável pelo id
        public int PessoaId { get; set; }
    }
}