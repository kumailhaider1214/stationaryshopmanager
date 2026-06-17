using App.Core.Data;
using App.Core.Enums;
using App.Core.Interfaces;
using App.Core.Models;
using App.Core.Services;

try
{
    var dbPath = DatabasePath.GetDefaultPath();
    var db = new SQLiteDatabase(dbPath);
    db.EnsureCreated();

    IProductService productService = new SQLiteProductService(db);
    ICustomerService customerService = new SQLiteCustomerService(db);
    IOrderService orderService = new SQLiteOrderService(db);

    DemoDataSeeder.Seed(productService, customerService, orderService);

    RunMenu(productService, customerService, orderService, dbPath);
}
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex);
    Environment.ExitCode = 1;
}

static void RunMenu(IProductService productService, ICustomerService customerService, IOrderService orderService, string dbPath)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("Stationery Shop Manager");
        Console.WriteLine($"Database: {dbPath}");
        Console.WriteLine();
        Console.WriteLine("1. List products");
        Console.WriteLine("2. Add product");
        Console.WriteLine("3. List customers");
        Console.WriteLine("4. Add customer");
        Console.WriteLine("5. List orders");
        Console.WriteLine("6. Add sample order");
        Console.WriteLine("7. Re-seed demo data");
        Console.WriteLine("0. Exit");
        Console.WriteLine();
        Console.Write("Choose: ");

        var choice = Console.ReadLine()?.Trim();
        Console.WriteLine();

        try
        {
            switch (choice)
            {
                case "1":
                    PrintProducts(productService.GetAll());
                    Pause();
                    break;
                case "2":
                    AddProduct(productService);
                    Pause();
                    break;
                case "3":
                    PrintCustomers(customerService.GetAll());
                    Pause();
                    break;
                case "4":
                    AddCustomer(customerService);
                    Pause();
                    break;
                case "5":
                    PrintOrders(orderService.GetAll());
                    Pause();
                    break;
                case "6":
                    AddSampleOrder(productService, customerService, orderService);
                    Pause();
                    break;
                case "7":
                    DemoDataSeeder.Seed(productService, customerService, orderService);
                    Console.WriteLine("Demo data seeded.");
                    Pause();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    Pause();
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            Pause();
        }
    }
}

static void AddProduct(IProductService productService)
{
    var name = PromptNonEmpty("Product name: ");
    var category = PromptEnum("Category", Enum.GetValues<ProductCategoryEnum>());
    var price = PromptDecimal("Price: ");
    var stock = PromptInt("Stock qty: ");

    productService.Add(new Product
    {
        Name = name,
        Category = category,
        Price = price,
        StockQty = stock
    });

    Console.WriteLine("Product added.");
}

static void AddCustomer(ICustomerService customerService)
{
    var name = PromptNonEmpty("Customer name: ");
    var phone = PromptOptional("Phone: ");
    var email = PromptOptional("Email: ");

    customerService.Add(new Customer
    {
        Name = name,
        Phone = phone,
        Email = email
    });

    Console.WriteLine("Customer added.");
}

static void AddSampleOrder(IProductService productService, ICustomerService customerService, IOrderService orderService)
{
    var products = productService.GetAll();
    var customers = customerService.GetAll();

    if (products.Count == 0 || customers.Count == 0)
    {
        Console.WriteLine("Need at least 1 product and 1 customer.");
        return;
    }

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
                Qty = 1,
                UnitPrice = products[0].Price
            }
        }
    };

    orderService.Add(order);
    Console.WriteLine($"Order added for {customers[0].Name} using {products[0].Name}.");
}

static void PrintProducts(List<Product> products)
{
    Console.WriteLine($"Products ({products.Count})");
    foreach (var p in products)
        Console.WriteLine($"- {p.Id} | {p.Name} | {p.Category} | {p.Price:0.00} | Stock {p.StockQty}");
}

static void PrintCustomers(List<Customer> customers)
{
    Console.WriteLine($"Customers ({customers.Count})");
    foreach (var c in customers)
        Console.WriteLine($"- {c.Id} | {c.Name} | {c.Phone} | {c.Email}");
}

static void PrintOrders(List<Order> orders)
{
    Console.WriteLine($"Orders ({orders.Count})");
    foreach (var o in orders)
    {
        Console.WriteLine($"- {o.Id} | {o.CustomerName} | {o.Status} | {o.Date:O} | Items {o.ItemCount} | Total {o.TotalAmount:0.00}");
        foreach (var item in o.Items)
            Console.WriteLine($"  - {item.ProductName} x{item.Qty} @ {item.UnitPrice:0.00}");
    }
}

static string PromptNonEmpty(string label)
{
    while (true)
    {
        Console.Write(label);
        var input = Console.ReadLine()?.Trim();
        if (!string.IsNullOrWhiteSpace(input))
            return input;
        Console.WriteLine("Value required.");
    }
}

static string PromptOptional(string label)
{
    Console.Write(label);
    return Console.ReadLine()?.Trim() ?? string.Empty;
}

static decimal PromptDecimal(string label)
{
    while (true)
    {
        Console.Write(label);
        if (decimal.TryParse(Console.ReadLine(), out var value))
            return value;
        Console.WriteLine("Enter valid number.");
    }
}

static int PromptInt(string label)
{
    while (true)
    {
        Console.Write(label);
        if (int.TryParse(Console.ReadLine(), out var value))
            return value;
        Console.WriteLine("Enter valid integer.");
    }
}

static TEnum PromptEnum<TEnum>(string label, TEnum[] values) where TEnum : struct, Enum
{
    while (true)
    {
        Console.WriteLine(label + ":");
        for (var i = 0; i < values.Length; i++)
            Console.WriteLine($"  {i + 1}. {values[i]}");
        Console.Write("Choose: ");

        if (int.TryParse(Console.ReadLine(), out var index) && index >= 1 && index <= values.Length)
            return values[index - 1];

        Console.WriteLine("Invalid selection.");
    }
}

static void Pause()
{
    Console.WriteLine();
    Console.Write("Press Enter to continue...");
    Console.ReadLine();
}
