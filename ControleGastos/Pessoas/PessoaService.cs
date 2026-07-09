using ControleGastos.Data;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Pessoas
{
    public class PessoaService
    {
        private readonly AppDbContext _context;

        public PessoaService(AppDbContext context)
        {
            _context = context;
        }

        // Cadastrar uma nova pessoa no banco de dados
        public void Cadastrar(Pessoa pessoa)
        {
            if (string.IsNullOrWhiteSpace(pessoa.Nome))
            {
                throw new Exception("Nome é obrigatório.");
            }

            if (pessoa.Idade < 0) // Verifica se a idade é válida
            {
                throw new Exception("Idade inválida.");
            }

            if (_context.Pessoas.Any(p => p.Nome.ToLower() == pessoa.Nome.ToLower())) // Verifica se já existe uma pessoa com o mesmo nome
            {
                throw new Exception("Pessoa com esse nome já cadastrada.");
            }

            _context.Pessoas.Add(pessoa);

            _context.SaveChanges();
        }

        // Lista todas as pessoas do banco de dados
        public List<Pessoa> Listar()
        {
            return _context.Pessoas.ToList();
        }

        // Exclui uma pessoa do banco de dados pelo ID
        public void Excluir(int id)
        {
            Pessoa? pessoa = _context.Pessoas.Find(id);

            if (pessoa == null)
            {
                throw new Exception("Pessoa não encontrada.");
            }

            // Remove todas as transações dessa pessoa
            var transacoes = _context.Transacoes
                .Where(t => t.PessoaId == id);

            _context.Transacoes.RemoveRange(transacoes);

            // Remove a pessoa do banco de dados
            _context.Pessoas.Remove(pessoa);

            _context.SaveChanges();
        }
    }
}