using ControleGastos.Data;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Totais
{
    public class TotaisService
    {
        private readonly AppDbContext _context;

        public TotaisService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<object> ListarTotaisAsync()
        {
            // Calcula os totais de cada pessoa de forma assíncrona
            var pessoasRaw = await _context.Pessoas
                .Select(p => new
                {
                    Nome = p.Nome,
                    Id = p.Id
                })
                .ToListAsync();

            var resultado = new List<object>();

            foreach (var p in pessoasRaw)
            {
                var receitas = await _context.Transacoes
                    .Where(t => t.PessoaId == p.Id && t.Tipo == "Receita")
                    .SumAsync(t => (decimal?)t.Valor) ?? 0;

                var despesas = await _context.Transacoes
                    .Where(t => t.PessoaId == p.Id && t.Tipo == "Despesa")
                    .SumAsync(t => (decimal?)t.Valor) ?? 0;

                resultado.Add(new
                {
                    Nome = p.Nome,
                    Receitas = receitas,
                    Despesas = despesas,
                    Saldo = receitas - despesas
                });
            }

            // Converter resultado para tipo dinâmico com propriedades acessíveis
            var resultadoTipado = resultado.Select(r => {
                var p = (dynamic)r;
                return new {
                    Nome = (string)p.Nome,
                    Receitas = (decimal)p.Receitas,
                    Despesas = (decimal)p.Despesas,
                    Saldo = (decimal)p.Saldo
                };
            }).ToList();

            // Totais gerais
            decimal receitasGerais = resultadoTipado.Sum(x => x.Receitas);
            decimal despesasGerais = resultadoTipado.Sum(x => x.Despesas);
            decimal saldoGeral = receitasGerais - despesasGerais;

            return new
            {
                Pessoas = resultadoTipado,
                ReceitasGerais = receitasGerais,
                DespesasGerais = despesasGerais,
                SaldoGeral = saldoGeral
            };
        }
    }
}