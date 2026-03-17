using Microsoft.EntityFrameworkCore;
using FinanceDash.Core.Entities.Categories;
using FinanceDash.Core.Entities.Transactions;

namespace FinanceDash.Infrastructure.Database.Context;

public class AppDbContext : DbContext
{
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Category> Categories => Set<Category>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Description).HasMaxLength(300).IsRequired();
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.Property(x => x.Type).HasConversion<int>();
            e.HasOne<Category>().WithMany().HasForeignKey(x => x.CategoryId);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<Category>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Color).HasMaxLength(10);
            e.Property(x => x.Icon).HasMaxLength(50);
        });
    }
}
