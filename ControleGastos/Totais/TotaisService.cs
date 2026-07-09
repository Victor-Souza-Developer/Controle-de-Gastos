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

        public object ListarTotais()
        {
            // Calcula os totais de cada pessoa
            var pessoas = _context.Pessoas
                .Select(p => new
                {
                    Nome = p.Nome,

                    Receitas = _context.Transacoes
                        .Where(t => t.PessoaId == p.Id && t.Tipo == "Receita")
                        .Sum(t => (decimal?)t.Valor) ?? 0,//Principalmente se a pessoa for menor de idade 

                    Despesas = _context.Transacoes
                        .Where(t => t.PessoaId == p.Id && t.Tipo == "Despesa")
                        .Sum(t => (decimal?)t.Valor) ?? 0
                })
                .ToList();

            // Monta o retorno
            var resultado = pessoas.Select(p => new
            {
                p.Nome,
                p.Receitas,
                p.Despesas,
                Saldo = p.Receitas - p.Despesas
            }).ToList();

            // Totais gerais
            decimal receitasGerais = resultado.Sum(x => x.Receitas);

            decimal despesasGerais = resultado.Sum(x => x.Despesas);

            decimal saldoGeral = receitasGerais - despesasGerais;

            return new
            {
                Pessoas = resultado,

                ReceitasGerais = receitasGerais,

                DespesasGerais = despesasGerais,

                SaldoGeral = saldoGeral
            };
        }
    }
}