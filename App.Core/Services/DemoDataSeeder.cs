using App.Core.Enums;
using App.Core.Interfaces;
using App.Core.Models;

namespace App.Core.Services;

public static class DemoDataSeeder
{
    public static void Seed(IProductService productService, ICustomerService customerService, IOrderService orderService)
    {
        if (!productService.GetAll().Any())
        {
            productService.Add(new Product { Name = "Ballpoint Pen", Category = ProductCategoryEnum.Pens, Price = 1.50m, StockQty = 120 });
            productService.Add(new Product { Name = "HB Pencil", Category = ProductCategoryEnum.Pencils, Price = 0.75m, StockQty = 200 });
            productService.Add(new Product { Name = "A5 Notebook", Category = ProductCategoryEnum.Notebooks, Price = 3.20m, StockQty = 80 });
            productService.Add(new Product { Name = "Printer Paper", Category = ProductCategoryEnum.Paper, Price = 5.99m, StockQty = 50 });
            productService.Add(new Product { Name = "Stapler", Category = ProductCategoryEnum.OfficeSupplies, Price = 6.25m, StockQty = 30 });
        }

        if (!customerService.GetAll().Any())
        {
            customerService.Add(new Customer { Name = "Ahmad Khan", Phone = "555-0101", Email = "ahmad@example.com" });
            customerService.Add(new Customer { Name = "Sara Ali", Phone = "555-0102", Email = "sara@example.com" });
            customerService.Add(new Customer { Name = "Omar Noor", Phone = "555-0103", Email = "omar@example.com" });
        }

        if (!orderService.GetAll().Any())
        {
            var products = productService.GetAll();
            var customers = customerService.GetAll();
            if (products.Count > 0 && customers.Count > 0)
            {
                var order = new Order
                {
                    CustomerId = customers[0].Id,
                    CustomerName = customers[0].Name,
                    Status = OrderStatusEnum.Pending,
                    Date = DateTime.UtcNow,
                    Items = new List<OrderItem>
                    {
                        new OrderItem
                        {
                            ProductId = products[0].Id,
                            ProductName = products[0].Name,
                            Qty = 2,
                            UnitPrice = products[0].Price
                        }
                    }
                };

                orderService.Add(order);
            }
        }
    }
}
