using MediatR;
using PaymentService.DataAccess.Models;

namespace PaymentServiceApi.UseCases
{
    /// <summary>
    /// Запрос для получения платежа по его Id
    /// </summary>
    public record GetPaymentByIdQuery(int Id) : IRequest<Payment?>;
}
