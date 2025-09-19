using MediatR;
using PaymentService.DataAccess.Models;

namespace PaymentServiceApi.UseCases
{
    public record UpdatePaymentStatusCommand(int Id, string Status) : IRequest<Payment>;
}
