using App.Core.Enums;

namespace App.Core.Models;

public sealed class Order
{
    public Order()
    {
        Id = Guid.NewGuid();
        Items = new List<OrderItem>();
        Date = DateTime.UtcNow;
        Status = OrderStatusEnum.Pending;
    }

    public Guid Id { get; set; }
    public Guid? CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public OrderStatusEnum Status { get; set; }
    public DateTime Date { get; set; }
    public List<OrderItem> Items { get; set; }

    public int ItemCount => Items?.Count ?? 0;
    public decimal TotalAmount => Items?.Sum(i => i.LineTotal) ?? 0m;
}
