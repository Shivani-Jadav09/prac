using Microsoft.EntityFrameworkCore;
using System.Reflection;

using Entities.Model;

namespace Entities.DBContext
{
    public class AppDbContext : DbContext
    {
        // Constructor
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // 🔹 DbSets (Tables)
        public DbSet<Payment> Payments { get; set; }

        // 🔹 Configure models
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Automatically apply all configurations (Fluent API)
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Example manual config (optional)
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Amount)
                      .IsRequired();

                entity.Property(p => p.Status)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(p => p.StripeSessionId)
                      .HasMaxLength(200);
            });
        }
    }
}