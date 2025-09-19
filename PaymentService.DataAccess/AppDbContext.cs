using Microsoft.EntityFrameworkCore;
using PaymentService.DataAccess.Models;
using PaymentService.DataAccess.Configurations;

namespace PaymentService.DataAccess
{
    public class AppDbContext : DbContext, IDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new PaymentConfiguration());
        }
    }
}
