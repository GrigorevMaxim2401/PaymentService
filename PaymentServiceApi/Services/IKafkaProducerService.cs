using Confluent.Kafka;
using System.Text.Json;

namespace PaymentServiceApi.Services
{
    /// <summary>
    /// Сервис для отправки событий в Kafka о статусе платежа
    /// </summary>
    public interface IKafkaProducerService
    {
        /// <summary>
        /// Отправляет сообщение о изменении статуса платежа в Kafka
        /// </summary>
        Task ProducePaymentStatusChangedAsync(object message, CancellationToken cancellationToken = default);
    }
    /// <summary>
    /// Реализация Kafka Producer для PaymentService
    /// </summary>
    public class KafkaProducerService : IKafkaProducerService, IDisposable
    {
        private readonly IProducer<Null, string> _producer;
        /// <summary>
        /// Конструктор создаёт Kafka Producer с настройками сервера
        /// </summary>
        public KafkaProducerService()
        {
            // Конфигурация Kafka Producer с указанием сервера
            var config = new ProducerConfig { BootstrapServers = "localhost:9092" };
            _producer = new ProducerBuilder<Null, string>(config).Build();
        }
        /// <summary>
        /// Сериализует объект и отправляет в топик "payment_status_changed"
        /// </summary>
        public async Task ProducePaymentStatusChangedAsync(object message, CancellationToken cancellationToken = default)
        {
            // Сериализация сообщения в JSON и отправка в топик "payment_status_changed"
            var json = JsonSerializer.Serialize(message);
            await _producer.ProduceAsync("payment_status_changed", new Message<Null, string> { Value = json }, cancellationToken);
        }
        /// <summary>
        /// Освобождение ресурсов Kafka Producer
        /// </summary>
        public void Dispose()
        {
            _producer.Dispose();
        }
    }
}
