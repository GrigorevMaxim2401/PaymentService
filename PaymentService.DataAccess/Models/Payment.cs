namespace PaymentService.DataAccess.Models
{
    /// <summary>
    /// Модель для хранения информации о платеже.
    /// Используется в PaymentService для управления статусами платежей.
    /// </summary>
    public class Payment
    {
        /// <summary>
        /// Уникальный идентификатор платежа (Id заказа).
        /// Используется для связи с заказом в OrderService.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Сумма платежа.
        /// Хранится в виде десятичного числа с высокой точностью.
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Статус платежа.
        /// Возможные значения: "Pending" – в процессе оплаты,
        /// "Pending" – в процессе оплаты, "Success" – оплачен, "Cancel" – оплата отменена.
        /// Модификатор required гарантирует, что свойство должно быть установлено при создании объекта.
        /// </summary>
        public required string Status { get; set; }
    }
}
