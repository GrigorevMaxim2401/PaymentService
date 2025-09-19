using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using PaymentService.DataAccess;
using PaymentService.DataAccess.Models;
using Confluent.Kafka;
using System.Text.Json;

namespace PaymentServiceApi.UseCases
{
    public class UpdatePaymentStatusCommandHandler : IRequestHandler<UpdatePaymentStatusCommand, Payment>
    {
        private readonly AppDbContext _db;
        private readonly ILogger<UpdatePaymentStatusCommandHandler> _logger;

        public UpdatePaymentStatusCommandHandler(AppDbContext db, ILogger<UpdatePaymentStatusCommandHandler> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<Payment> Handle(UpdatePaymentStatusCommand request, CancellationToken cancellationToken)
        {
            var payment = await _db.Payments.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

            if (payment == null)
            {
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
                payment.Status = request.Status;
                _db.Payments.Update(payment);
            }

            await _db.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Статус оплаты для заказа ID={Id} установлен как {Status}", payment.Id, payment.Status);

            try
            {
                var config = new ProducerConfig { BootstrapServers = "localhost:9092" };

                using var producer = new ProducerBuilder<Null, string>(config).Build();

                var message = JsonSerializer.Serialize(new
                {
                    payment.Id,
                    payment.Amount,
                    payment.Status
                });

                await producer.ProduceAsync(
                    "payment_status_changed",
                    new Message<Null, string> { Value = message },
                    cancellationToken
                );

                _logger.LogInformation("Отправлено событие PaymentStatusChanged в Kafka для заказа ID={Id}", payment.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при отправке события в Kafka для заказа ID={Id}", payment.Id);
            }

            return payment;
        }
    }
}
