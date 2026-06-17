using App.Core.Interfaces;
using App.WindowsApp.Views;

namespace App.WindowsApp.Forms;

public sealed class MainForm : Form
{
    private readonly IProductService _productService;
    private readonly ICustomerService _customerService;
    private readonly IOrderService _orderService;
    private readonly Dictionary<Type, UserControl> _viewCache = new();
    private Panel _contentPanel = null!;
    private Panel _navPanel = null!;
    private ToolStripStatusLabel _statusLabel = null!;

    public MainForm(IProductService productService, ICustomerService customerService, IOrderService orderService)
    {
        _productService = productService;
        _customerService = customerService;
        _orderService = orderService;

        InitializeComponent();
        Load += OnLoad;
    }

    private void OnLoad(object? sender, EventArgs e)
    {
        ShowDashboard();
    }

    private void InitializeComponent()
    {
        Text = "Stationery Shop Manager";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 1100;
        Height = 700;

        _navPanel = new Panel
        {
            Dock = DockStyle.Left,
            Width = 180,
            Padding = new Padding(8)
        };

        var navButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false
        };

        var btnDashboard = CreateNavButton("Dashboard", (_, _) => ShowDashboard());
        var btnProducts = CreateNavButton("Products", (_, _) => ShowProducts());
        var btnCustomers = CreateNavButton("Customers", (_, _) => ShowCustomers());
        var btnOrders = CreateNavButton("Orders", (_, _) => ShowOrders());

        navButtons.Controls.Add(btnDashboard);
        navButtons.Controls.Add(btnProducts);
        navButtons.Controls.Add(btnCustomers);
        navButtons.Controls.Add(btnOrders);

        _navPanel.Controls.Add(navButtons);

        _contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(8)
        };

        var statusStrip = new StatusStrip();
        _statusLabel = new ToolStripStatusLabel
        {
            Text = "Local user: Demo Admin | Ready"
        };
        statusStrip.Items.Add(_statusLabel);

        Controls.Add(_contentPanel);
        Controls.Add(_navPanel);
        Controls.Add(statusStrip);
    }

    private Button CreateNavButton(string text, EventHandler clickHandler)
    {
        var button = new Button
        {
            Text = text,
            Width = 150,
            Height = 40,
            Margin = new Padding(4)
        };
        button.Click += clickHandler;
        return button;
    }

    private void ShowDashboard()
    {
        ShowView(() => new DashboardView(_productService, _customerService, _orderService));
        SetStatus("Dashboard");
    }

    private void ShowProducts()
    {
        ShowView(() => new ProductsView(_productService));
        SetStatus("Products");
    }

    private void ShowCustomers()
    {
        ShowView(() => new CustomersView(_customerService));
        SetStatus("Customers");
    }

    private void ShowOrders()
    {
        ShowView(() => new OrdersView(_orderService, _customerService, _productService));
        SetStatus("Orders");
    }

    private void ShowView<T>(Func<T> factory) where T : UserControl
    {
        if (!_viewCache.TryGetValue(typeof(T), out var control))
        {
            control = factory();
            control.Dock = DockStyle.Fill;
            _viewCache[typeof(T)] = control;
        }

        _contentPanel.Controls.Clear();
        _contentPanel.Controls.Add(control);
    }

    private void SetStatus(string message)
    {
        _statusLabel.Text = $"Local user: Demo Admin | {message}";
    }
}
