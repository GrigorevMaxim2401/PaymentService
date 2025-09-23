using MediatR;
using PaymentService.DataAccess.Models;

namespace PaymentServiceApi.UseCases
{
    /// <summary>
    /// Команда для обновления или создания статуса платежа
    /// </summary>
    public record UpdatePaymentStatusCommand(int Id, string Status) : IRequest<Payment>;
}
