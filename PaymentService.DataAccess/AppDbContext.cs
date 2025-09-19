using Microsoft.EntityFrameworkCore;
using PaymentService.DataAccess.Models;
using PaymentService.DataAccess.Configurations;

namespace PaymentService.DataAccess
{
    /// <summary>
    /// Контекст базы данных для PaymentService, реализует интерфейс IDbContext
    /// </summary>
    public class AppDbContext : DbContext, IDbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        /// <summary>
        /// Таблица платежей
        /// </summary>
        public DbSet<Payment> Payments { get; set; } = null!; // required свойства
        /// <summary>
        /// Применяем конфигурацию модели Payment
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new PaymentConfiguration());
        }
    }
}
