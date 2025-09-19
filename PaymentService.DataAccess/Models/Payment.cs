namespace PaymentService.DataAccess.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public required string Status { get; set; }
    }
}
