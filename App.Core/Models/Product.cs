using App.Core.Enums;

namespace App.Core.Models;

public sealed class Product
{
    public Product()
    {
        Id = Guid.NewGuid();
    }

    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ProductCategoryEnum Category { get; set; } = ProductCategoryEnum.Pens;
    public decimal Price { get; set; }
    public int StockQty { get; set; }
}
