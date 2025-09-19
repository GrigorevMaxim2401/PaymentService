using Microsoft.EntityFrameworkCore;
using PaymentService.DataAccess.Models;

namespace PaymentService.DataAccess
{
    /// <summary>
    /// Интерфейс для работы с контекстом базы данных PaymentService
    /// </summary>
    public interface IDbContext
    {
        /// <summary>
        /// Таблица платежей
        /// </summary>
        DbSet<Payment> Payments { get; set; }
        /// <summary>
        /// Сохраняет изменения в базе данных асинхронно
        /// </summary>
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
