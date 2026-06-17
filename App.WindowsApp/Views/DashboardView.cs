using App.Core.Interfaces;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;

namespace App.WindowsApp.Views;

public sealed class DashboardView : UserControl
{
    private readonly IProductService _productService;
    private readonly ICustomerService _customerService;
    private readonly IOrderService _orderService;
    private Label _lblProducts = null!;
    private Label _lblCustomers = null!;
    private Label _lblOrders = null!;
    private Label _lblRevenue = null!;
    private Chart _productChart = null!;
    private Chart _orderChart = null!;

    public DashboardView(IProductService productService, ICustomerService customerService, IOrderService orderService)
    {
        _productService = productService;
        _customerService = customerService;
        _orderService = orderService;

        InitializeComponent();
        Load += (_, _) => RefreshData();
    }

    private void InitializeComponent()
    {
        Dock = DockStyle.Fill;

        var title = new Label
        {
            Text = "Dashboard",
            Font = new Font(Font.FontFamily, 16, FontStyle.Bold),
            AutoSize = true,
            Padding = new Padding(0, 0, 0, 8)
        };

        var summaryPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            RowCount = 4,
            AutoSize = true
        };
        summaryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
        summaryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));

        summaryPanel.Controls.Add(new Label { Text = "Total Products", AutoSize = true }, 0, 0);
        _lblProducts = new Label { Text = "0", AutoSize = true, Font = new Font(Font.FontFamily, 12, FontStyle.Bold) };
        summaryPanel.Controls.Add(_lblProducts, 1, 0);

        summaryPanel.Controls.Add(new Label { Text = "Total Customers", AutoSize = true }, 0, 1);
        _lblCustomers = new Label { Text = "0", AutoSize = true, Font = new Font(Font.FontFamily, 12, FontStyle.Bold) };
        summaryPanel.Controls.Add(_lblCustomers, 1, 1);

        summaryPanel.Controls.Add(new Label { Text = "Total Orders", AutoSize = true }, 0, 2);
        _lblOrders = new Label { Text = "0", AutoSize = true, Font = new Font(Font.FontFamily, 12, FontStyle.Bold) };
        summaryPanel.Controls.Add(_lblOrders, 1, 2);

        summaryPanel.Controls.Add(new Label { Text = "Order Revenue", AutoSize = true }, 0, 3);
        _lblRevenue = new Label { Text = "0.00", AutoSize = true, Font = new Font(Font.FontFamily, 12, FontStyle.Bold) };
        summaryPanel.Controls.Add(_lblRevenue, 1, 3);

        _productChart = CreatePieChart("Product Categories");
        _orderChart = CreateColumnChart("Orders by Status");

        var chartsPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            RowCount = 1,
            AutoSize = true,
            Padding = new Padding(0, 12, 0, 0)
        };
        chartsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        chartsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        chartsPanel.Controls.Add(_productChart, 0, 0);
        chartsPanel.Controls.Add(_orderChart, 1, 0);

        var root = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false
        };

        root.Controls.Add(title);
        root.Controls.Add(summaryPanel);
        root.Controls.Add(chartsPanel);
        Controls.Add(root);
    }

    private void RefreshData()
    {
        var products = _productService.GetAll();
        var customers = _customerService.GetAll();
        var orders = _orderService.GetAll();

        _lblProducts.Text = products.Count.ToString();
        _lblCustomers.Text = customers.Count.ToString();
        _lblOrders.Text = orders.Count.ToString();
        _lblRevenue.Text = orders.Sum(o => o.TotalAmount).ToString("0.00");

        UpdatePieChart(_productChart, products.GroupBy(p => p.Category).OrderBy(g => g.Key).Select(g => (g.Key.ToString(), g.Count())));
        UpdateColumnChart(_orderChart, orders.GroupBy(o => o.Status).OrderBy(g => g.Key).Select(g => (g.Key.ToString(), g.Count())));
    }

    private static Chart CreatePieChart(string title)
    {
        var chart = new Chart
        {
            Height = 260,
            Dock = DockStyle.Top,
            Margin = new Padding(0)
        };

        var area = new ChartArea();
        chart.ChartAreas.Add(area);
        chart.Legends.Add(new Legend());

        var series = new Series
        {
            ChartType = SeriesChartType.Pie,
            IsValueShownAsLabel = true,
            ChartArea = area.Name,
            LegendText = "#VALX"
        };
        chart.Series.Add(series);
        chart.Titles.Add(title);
        return chart;
    }

    private static Chart CreateColumnChart(string title)
    {
        var chart = new Chart
        {
            Height = 260,
            Dock = DockStyle.Top,
            Margin = new Padding(0)
        };

        var area = new ChartArea();
        area.AxisX.Interval = 1;
        chart.ChartAreas.Add(area);
        chart.Legends.Add(new Legend());

        var series = new Series
        {
            ChartType = SeriesChartType.Column,
            IsValueShownAsLabel = true,
            ChartArea = area.Name
        };
        chart.Series.Add(series);
        chart.Titles.Add(title);
        return chart;
    }

    private static void UpdatePieChart(Chart chart, IEnumerable<(string Label, int Value)> data)
    {
        var series = chart.Series[0];
        series.Points.Clear();

        foreach (var (label, value) in data)
            series.Points.AddXY(label, value);
    }

    private static void UpdateColumnChart(Chart chart, IEnumerable<(string Label, int Value)> data)
    {
        var series = chart.Series[0];
        series.Points.Clear();

        foreach (var (label, value) in data)
            series.Points.AddXY(label, value);
    }
}
