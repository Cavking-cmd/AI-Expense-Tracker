using Microsoft.EntityFrameworkCore;
using TransactionService.Core.Entities;

namespace TransactionService.DataContext
{
    public class TransactionDbContext : DbContext
    {
        public TransactionDbContext(DbContextOptions<TransactionDbContext> options) : base(options)
        { }

        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.Property(t => t.Amount).HasPrecision(18, 2);
                entity.Property(t => t.Type).HasConversion<string>().HasMaxLength(20);
                entity.Property(t => t.Category).HasMaxLength(50);
                // MySql.EntityFrameworkCore can save a DateOnly but not read one back, so convert it here.
                entity.Property(t => t.Date)
                    .HasConversion(d => d.ToDateTime(TimeOnly.MinValue), d => DateOnly.FromDateTime(d))
                    .HasColumnType("date");
                entity.Property(t => t.Note).HasMaxLength(500);
                entity.HasIndex(t => t.Date);
            });
        }
    }
}
