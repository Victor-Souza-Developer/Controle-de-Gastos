using ControleGastos.Pessoas;
using ControleGastos.Transacoes;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Pessoa> Pessoas { get; set; }

        public DbSet<Transacao> Transacoes { get; set; }
    }
}