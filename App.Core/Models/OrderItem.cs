namespace App.Core.Models;

public sealed class OrderItem
{
    public OrderItem()
    {
        Id = Guid.NewGuid();
    }

    public Guid Id { get; set; }
    public Guid? ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Qty { get; set; }
    public decimal UnitPrice { get; set; }

    public decimal LineTotal => Qty * UnitPrice;
}
