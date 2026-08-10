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

        // Cadastra uma nova transação de forma assíncrona
        public async Task<TransacaoResponseDto> CadastrarAsync(TransacaoRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Descricao))
            {
                throw new ArgumentException("Descrição obrigatória.");
            }

            if (dto.Valor <= 0)
            {
                throw new ArgumentException("Valor inválido.");
            }

            if (dto.Tipo != "Receita" && dto.Tipo != "Despesa")
            {
                throw new ArgumentException("Tipo inválido. Deve ser 'Receita' ou 'Despesa'.");
            }

            // Procura a pessoa no banco assincronamente
            Pessoa? pessoa = await _context.Pessoas.FindAsync(dto.PessoaId);

            if (pessoa == null)
            {
                throw new KeyNotFoundException("Pessoa não encontrada.");
            }

            // Menores de idade só podem cadastrar despesas
            if (pessoa.Idade < 18 && dto.Tipo == "Receita")
            {
                throw new InvalidOperationException("Menores de idade só podem cadastrar despesas.");
            }

            var transacao = new Transacao
            {
                Descricao = dto.Descricao,
                Valor = dto.Valor,
                Tipo = dto.Tipo,
                PessoaId = dto.PessoaId
            };

            await _context.Transacoes.AddAsync(transacao);
            await _context.SaveChangesAsync();

            return new TransacaoResponseDto
            {
                Id = transacao.Id,
                Descricao = transacao.Descricao,
                Valor = transacao.Valor,
                Tipo = transacao.Tipo,
                PessoaId = transacao.PessoaId
            };
        }

        // Lista todas as transações de forma assíncrona
        public async Task<List<TransacaoResponseDto>> ListarAsync()
        {
            var transacoes = await _context.Transacoes.ToListAsync();
            return transacoes.Select(t => new TransacaoResponseDto
            {
                Id = t.Id,
                Descricao = t.Descricao,
                Valor = t.Valor,
                Tipo = t.Tipo,
                PessoaId = t.PessoaId
            }).ToList();
        }
    }
}