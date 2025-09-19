using MediatR;
using PaymentService.DataAccess.Models;

namespace PaymentServiceApi.UseCases
{
    /// <summary>
    ///  оманда дл€ обновлени€ или создани€ статуса платежа
    /// </summary>
    public record UpdatePaymentStatusCommand(int Id, string Status) : IRequest<Payment>;
}
