namespace Himmelbar.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string? GuestId { get; set; }
        public string? PhoneNumber { get; set; }
        public int TableId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Modtaget";

        public List<OrderLine> OrderLines { get; set; } = new();

        public decimal TotalPrice =>
            OrderLines.Sum(line => line.TotalPrice);
    }
}