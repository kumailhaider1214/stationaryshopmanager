using App.Core.Data;
using App.Core.Interfaces;
using App.Core.Services;
using App.WindowsApp.Forms;

namespace App.WindowsApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var dbPath = DatabasePath.GetDefaultPath();
        var database = new SQLiteDatabase(dbPath);
        database.EnsureCreated();

        IProductService productService = new SQLiteProductService(database);
        ICustomerService customerService = new SQLiteCustomerService(database);
        IOrderService orderService = new SQLiteOrderService(database);

        DemoDataSeeder.Seed(productService, customerService, orderService);

        Application.Run(new MainForm(productService, customerService, orderService));
    }
}
