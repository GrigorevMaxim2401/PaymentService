using MediatR;
using Microsoft.AspNetCore.Mvc;
using PaymentService.DataAccess.Models;
using PaymentServiceApi.UseCases;

namespace PaymentServiceApi.Controllers
{
    /// <summary>
    /// Контроллер для работы с платежами
    /// </summary>
    [ApiController]
    [Route("payments")]
    public class PaymentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PaymentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Создать или обновить платёж
        /// </summary>
        [HttpPost]
        public async Task<Payment> UpdateStatus([FromBody] UpdatePaymentStatusCommand command)
        {
            // Проверка на null
            if (command == null)
                throw new ArgumentNullException(nameof(command), "Тело запроса не должно быть пустым.");

            // Простая валидация
            if (command.Id <= 0)
                throw new ArgumentException("Id заказа должен быть положительным числом.");
            if (string.IsNullOrWhiteSpace(command.Status))
                throw new ArgumentException("Статус оплаты обязателен (Pending / Success / Cancel).");

            return await _mediator.Send(command);
        }

        /// <summary>
        /// Получить платёж по Id
        /// </summary>
        [HttpGet("{id}")]
        public async Task<Payment?> Get(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Id заказа должен быть положительным числом.");

            return await _mediator.Send(new GetPaymentByIdQuery(id));
        }
    }
}
