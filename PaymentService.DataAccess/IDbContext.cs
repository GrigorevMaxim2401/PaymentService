using Microsoft.EntityFrameworkCore;
using PaymentService.DataAccess.Models;

namespace PaymentService.DataAccess
{
    public interface IDbContext
    {
        DbSet<Payment> Payments { get; set; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
