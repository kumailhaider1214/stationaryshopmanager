using System;
using App.Core.Data;
using App.Core.Services;
using App.Core.Interfaces;
using App.Core.Models;
using Xunit;

namespace App.Tests;

public class ServicesTests
{
    private static string CreateTempDbPath()
    {
        var dir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "stationery_tests");
        System.IO.Directory.CreateDirectory(dir);
        return System.IO.Path.Combine(dir, $"test_{Guid.NewGuid():N}.db");
    }

    [Fact]
    public void ProductCustomerOrder_CRUD_Workflow()
    {
        var dbPath = CreateTempDbPath();
        var db = new SQLiteDatabase(dbPath);
        db.EnsureCreated();

        IProductService productService = new SQLiteProductService(db);
        ICustomerService customerService = new SQLiteCustomerService(db);
        IOrderService orderService = new SQLiteOrderService(db);

        // Add product
        var prod = new Product { Name = "Test Prod", Category = App.Core.Enums.ProductCategoryEnum.Accessories, Price = 9.99m, StockQty = 10 };
        productService.Add(prod);
        var all = productService.GetAll();
        Assert.Contains(all, p => p.Name == "Test Prod");

        // Add customer
        var cust = new Customer { Name = "Tester", Email = "t@test" };
        customerService.Add(cust);
        var customers = customerService.GetAll();
        Assert.Contains(customers, c => c.Name == "Tester");

        // Create order
        var order = new Order
        {
            CustomerId = customers[0].Id,
            CustomerName = customers[0].Name,
            Status = App.Core.Enums.OrderStatusEnum.Pending,
            Date = DateTime.UtcNow,
            Items = new System.Collections.Generic.List<OrderItem>
            {
                new OrderItem { ProductId = all[0].Id, ProductName = all[0].Name, Qty = 2, UnitPrice = all[0].Price }
            }
        };

        orderService.Add(order);
        var orders = orderService.GetAll();
        Assert.NotEmpty(orders);
        var fetched = orderService.GetById(orders[0].Id);
        Assert.NotNull(fetched);
        Assert.Single(fetched.Items);

        // Clean up files
        try { System.IO.File.Delete(dbPath); } catch { }
    }
}
