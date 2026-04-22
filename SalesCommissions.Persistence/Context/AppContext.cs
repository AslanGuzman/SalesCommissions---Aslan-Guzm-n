using Microsoft.EntityFrameworkCore;
using SalesCommissions.Domain.Entities;

namespace SalesCommissions.Persistence.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<CountryRule> CountryRules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CountryRule>(entity =>
            {
                entity.Property(e => e.CommissionRate)
                      .HasPrecision(5, 2);

                entity.HasData(
                    new CountryRule { Id = 1, Country = "India", CommissionRate = 0.10m },
                    new CountryRule { Id = 2, Country = "US", CommissionRate = 0.15m },
                    new CountryRule { Id = 3, Country = "UK", CommissionRate = 0.12m }
                );
            });
        }
    }
}