using MediatR;
using Microsoft.EntityFrameworkCore;
using PaymentService.DataAccess;
using PaymentService.DataAccess.Models;
using Microsoft.Extensions.Logging;
using PaymentServiceApi.Services;

namespace PaymentServiceApi.UseCases
{
    /// <summary>
    /// Обработчик запроса для получения платежа по Id
    /// </summary>
    public class GetPaymentByIdQueryHandler : IRequestHandler<GetPaymentByIdQuery, Payment?>
    {
        private readonly IDbContext _db;
        private readonly ILogger<GetPaymentByIdQueryHandler> _logger;
        /// <summary>
        /// Конструктор обработчика, принимает DbContext и логгер
        /// </summary>
        public GetPaymentByIdQueryHandler(IDbContext db, ILogger<GetPaymentByIdQueryHandler> logger)
        {
            _db = db;
            _logger = logger;
        }
        /// <summary>
        /// Обрабатывает запрос на получение платежа
        /// </summary>
        public async Task<Payment?> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
        {
            // Валидация входных данных
            if (request == null)
                throw new ArgumentNullException(nameof(request), "Запрос не может быть пустым.");
            if (request.Id <= 0)
                throw new ArgumentException("Id платежа должен быть больше 0.");

            // Получаем платёж по Id из базы данных
            var payment = await _db.Payments
                .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

            if (payment == null)
            {
                // Логируем предупреждение, если платёж не найден
                _logger.LogWarning("Платёж с ID={Id} не найден", request.Id);
            }
            else
            {
                // Логируем информацию о найденном платеже
                _logger.LogInformation("Получен платёж ID={Id}, статус={Status}", payment.Id, payment.Status);
            }

            return payment;
        }
    }
}
