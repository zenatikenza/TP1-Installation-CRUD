namespace FTELMarket.Models;

public class Order
{
    public int Id { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Total { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public List<OrderLine> Lines { get; set; } = [];
}