using ControleGastos.Data;
using ControleGastos.Pessoas;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Transacoes
{
    public class TransacaoService
    {
        private readonly AppDbContext _context;

        public TransacaoService(AppDbContext context)
        {
            _context = context;
        }

        // Cadastra uma nova transação
        public void Cadastrar(Transacao transacao)
        {
            if (string.IsNullOrWhiteSpace(transacao.Descricao))
            {
                throw new Exception("Descrição obrigatória.");
            }

            if (transacao.Valor <= 0)
            {
                throw new Exception("Valor inválido.");
            }

            if (transacao.Tipo != "Receita" && transacao.Tipo != "Despesa")
            {
                throw new Exception("Tipo inválido.");
            }

            // Procura a pessoa no banco
            Pessoa? pessoa = _context.Pessoas.Find(transacao.PessoaId);

            if (pessoa == null)
            {
                throw new Exception("Pessoa não encontrada.");
            }

            // Menores de idade só podem cadastrar despesas
            if (pessoa.Idade < 18 && transacao.Tipo == "Receita")
            {
                throw new Exception("Menores de idade só podem cadastrar despesas.");
            }

            _context.Transacoes.Add(transacao);

            _context.SaveChanges();
        }

        // Lista todas as transações
        public List<Transacao> Listar()
        {
            return _context.Transacoes.ToList();
        }
    }
}