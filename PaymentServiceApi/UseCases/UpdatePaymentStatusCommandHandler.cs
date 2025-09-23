using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PaymentService.DataAccess;
using PaymentService.DataAccess.Models;
using PaymentServiceApi.Services;

namespace PaymentServiceApi.UseCases
{
    /// <summary>
    /// Обработчик команды UpdatePaymentStatusCommand.
    /// Создаёт новый платёж или обновляет существующий, сохраняет в БД и отправляет событие в Kafka.
    /// </summary>
    public class UpdatePaymentStatusCommandHandler : IRequestHandler<UpdatePaymentStatusCommand, Payment>
    {
        private readonly IDbContext _db;
        private readonly ILogger<UpdatePaymentStatusCommandHandler> _logger;
        private readonly IKafkaProducerService _kafkaProducer;
        /// <summary>
        /// Конструктор для внедрения зависимостей: DbContext, логгера и Kafka Producer.
        /// </summary>
        public UpdatePaymentStatusCommandHandler(IDbContext db, ILogger<UpdatePaymentStatusCommandHandler> logger, IKafkaProducerService kafkaProducer)
        {
            _db = db;
            _logger = logger;
            _kafkaProducer = kafkaProducer;
        }
        /// <summary>
        /// Обработка команды: валидация входных данных, создание/обновление платежа, сохранение и публикация события.
        /// </summary>
        public async Task<Payment> Handle(UpdatePaymentStatusCommand request, CancellationToken cancellationToken)
        {
            // Валидация входных данных
            if (request == null)
                throw new ArgumentNullException(nameof(request), "Данные запроса не могут быть пустыми.");
            if (request.Id <= 0)
                throw new ArgumentException("Id платежа должен быть больше 0.");
            if (string.IsNullOrWhiteSpace(request.Status))
                throw new ArgumentException("Статус платежа обязателен.");

            // Поиск существующего платежа по Id
            var payment = await _db.Payments.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

            if (payment == null)
            {
                // Создание нового платежа, если он не найден
                payment = new Payment
                {
                    Id = request.Id,
                    Amount = 0,
                    Status = request.Status
                };
                _db.Payments.Add(payment);
            }
            else
            {
                // Обновление статуса существующего платежа
                payment.Status = request.Status;
                _db.Payments.Update(payment);
            }

            await _db.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Статус оплаты для заказа ID={Id} установлен как {Status}", payment.Id, payment.Status);

            // Отправка события в Kafka через сервис
            await _kafkaProducer.ProducePaymentStatusChangedAsync(new
            {
                payment.Id,
                payment.Amount,
                payment.Status
            }, cancellationToken);

            _logger.LogInformation("Отправлено событие PaymentStatusChanged в Kafka для заказа ID={Id}", payment.Id);

            return payment;
        }
    }
}
