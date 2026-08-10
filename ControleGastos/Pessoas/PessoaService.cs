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

        // Cadastrar uma nova pessoa no banco de dados de forma assíncrona
        public async Task<PessoaResponseDto> CadastrarAsync(PessoaRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome))
            {
                throw new ArgumentException("Nome é obrigatório.");
            }

            if (dto.Idade < 0)
            {
                throw new ArgumentException("Idade inválida.");
            }

            // Verifica se já existe uma pessoa com o mesmo nome
            var existePessoa = await _context.Pessoas
                .AnyAsync(p => p.Nome.ToLower() == dto.Nome.ToLower());

            if (existePessoa)
            {
                throw new InvalidOperationException("Pessoa com esse nome já cadastrada.");
            }

            var pessoa = new Pessoa
            {
                Nome = dto.Nome,
                Idade = dto.Idade
            };

            await _context.Pessoas.AddAsync(pessoa);
            await _context.SaveChangesAsync();

            return new PessoaResponseDto
            {
                Id = pessoa.Id,
                Nome = pessoa.Nome,
                Idade = pessoa.Idade
            };
        }

        // Lista todas as pessoas do banco de dados de forma assíncrona
        public async Task<List<PessoaResponseDto>> ListarAsync()
        {
            var pessoas = await _context.Pessoas.ToListAsync();
            return pessoas.Select(p => new PessoaResponseDto
            {
                Id = p.Id,
                Nome = p.Nome,
                Idade = p.Idade
            }).ToList();
        }

        // Exclui uma pessoa do banco de dados pelo ID de forma assíncrona
        public async Task ExcluirAsync(int id)
        {
            Pessoa? pessoa = await _context.Pessoas.FindAsync(id);

            if (pessoa == null)
            {
                throw new KeyNotFoundException("Pessoa não encontrada.");
            }

            // Remove todas as transações dessa pessoa
            var transacoes = _context.Transacoes
                .Where(t => t.PessoaId == id);

            _context.Transacoes.RemoveRange(transacoes);

            // Remove a pessoa do banco de dados
            _context.Pessoas.Remove(pessoa);

            await _context.SaveChangesAsync();
        }
    }
}