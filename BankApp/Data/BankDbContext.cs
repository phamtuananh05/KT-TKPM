using BankApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Data
{
    public class BankDbContext : DbContext
    {
        public BankDbContext(DbContextOptions<BankDbContext> options) : base(options)
        {
        }

        public DbSet<Account> Accounts { get; set; }

        public DbSet<BankTransaction> BankTransactions { get; set; }

        public DbSet<FraudLog> FraudLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Account>()
                .HasKey(a => a.Id);

            modelBuilder.Entity<Account>()
                .Property(a => a.Owner)
                .IsRequired();

            modelBuilder.Entity<BankTransaction>()
                .Property(t => t.Type)
                .IsRequired();

            modelBuilder.Entity<FraudLog>()
                .Property(f => f.Message)
                .IsRequired();
        }
    }
}