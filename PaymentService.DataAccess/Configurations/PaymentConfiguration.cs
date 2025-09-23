using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentService.DataAccess.Models;

namespace PaymentService.DataAccess.Configurations
{
    /// <summary>
    /// Конфигурация модели Payment для Entity Framework Core
    /// </summary>
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("payments");
            // Указываем первичный ключ
            builder.HasKey(p => p.Id);
            // Настраиваем свойства с ограничениями
            builder.Property(p => p.Amount).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(p => p.Status).IsRequired().HasMaxLength(50);
        }
    }
}
