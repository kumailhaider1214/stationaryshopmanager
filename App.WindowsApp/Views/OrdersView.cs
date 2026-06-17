using App.Core.Interfaces;
using App.Core.Models;
using App.WindowsApp.Enums;
using App.WindowsApp.Forms;
using System.Linq;

namespace App.WindowsApp.Views;

public sealed class OrdersView : UserControl
{
    private readonly IOrderService _orderService;
    private readonly ICustomerService _customerService;
    private readonly IProductService _productService;
    private readonly BindingSource _bindingSource = new();
    private DataGridView _grid = null!;
    private string? _sortColumn;
    private SortOrder _sortOrder = SortOrder.None;

    public OrdersView(IOrderService orderService, ICustomerService customerService, IProductService productService)
    {
        _orderService = orderService;
        _customerService = customerService;
        _productService = productService;
        InitializeComponent();
        Load += (_, _) => RefreshGrid();
    }

    private void InitializeComponent()
    {
        Dock = DockStyle.Fill;

        var toolStrip = new ToolStrip();
        var btnAdd = new ToolStripButton("Add");
        var btnEdit = new ToolStripButton("Edit");
        var btnView = new ToolStripButton("View");
        var btnDelete = new ToolStripButton("Delete");

        btnAdd.Click += (_, _) => AddOrder();
        btnEdit.Click += (_, _) => EditOrder();
        btnView.Click += (_, _) => ViewOrder();
        btnDelete.Click += (_, _) => DeleteOrder();

        toolStrip.Items.AddRange(new ToolStripItem[] { btnAdd, btnEdit, btnView, btnDelete });

        _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false
        };

        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Id", Visible = false });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CustomerName", HeaderText = "Customer", Width = 200 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "Status", Width = 120 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Date", HeaderText = "Date", Width = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "g" } });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ItemCount", HeaderText = "Items", Width = 60 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalAmount", HeaderText = "Total", Width = 90, DefaultCellStyle = new DataGridViewCellStyle { Format = "0.00" } });

        _grid.ColumnHeaderMouseClick += Grid_ColumnHeaderMouseClick;
        _grid.DataSource = _bindingSource;

        Controls.Add(_grid);
        Controls.Add(toolStrip);
    }

    private void RefreshGrid()
    {
        var orders = _orderService.GetAll();
        var customerMap = _customerService.GetAll().ToDictionary(c => c.Id, c => c.Name);

        foreach (var order in orders)
        {
            if (order.CustomerId.HasValue && customerMap.TryGetValue(order.CustomerId.Value, out var name))
                order.CustomerName = name;
        }

        _bindingSource.DataSource = ApplySort(orders);
        ApplySortGlyphs();
    }

    private Order? GetSelectedOrder()
    {
        return _bindingSource.Current as Order;
    }

    private void AddOrder()
    {
        using var form = new OrderForm(FormMode.Add, null, _orderService, _customerService, _productService);
        if (form.ShowDialog() == DialogResult.OK)
            RefreshGrid();
    }

    private void EditOrder()
    {
        var selected = GetSelectedOrder();
        if (selected == null)
        {
            MessageBox.Show("Select an order first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var fullOrder = _orderService.GetById(selected.Id) ?? selected;
        using var form = new OrderForm(FormMode.Edit, fullOrder, _orderService, _customerService, _productService);
        if (form.ShowDialog() == DialogResult.OK)
            RefreshGrid();
    }

    private void ViewOrder()
    {
        var selected = GetSelectedOrder();
        if (selected == null)
        {
            MessageBox.Show("Select an order first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var fullOrder = _orderService.GetById(selected.Id) ?? selected;
        using var form = new OrderForm(FormMode.View, fullOrder, _orderService, _customerService, _productService);
        form.ShowDialog();
    }

    private void DeleteOrder()
    {
        var selected = GetSelectedOrder();
        if (selected == null)
        {
            MessageBox.Show("Select an order first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var result = MessageBox.Show("Delete selected order?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result != DialogResult.Yes)
            return;

        _orderService.Delete(selected.Id);
        RefreshGrid();
    }

    private void Grid_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        var column = _grid.Columns[e.ColumnIndex];
        if (string.IsNullOrWhiteSpace(column.DataPropertyName))
            return;

        if (_sortColumn == column.DataPropertyName)
            _sortOrder = _sortOrder == SortOrder.Ascending ? SortOrder.Descending : SortOrder.Ascending;
        else
        {
            _sortColumn = column.DataPropertyName;
            _sortOrder = SortOrder.Ascending;
        }

        RefreshGrid();
    }

    private List<Order> ApplySort(List<Order> orders)
    {
        if (string.IsNullOrWhiteSpace(_sortColumn) || _sortOrder == SortOrder.None)
            return orders;

        var ordered = _sortOrder == SortOrder.Ascending
            ? _sortColumn switch
            {
                nameof(Order.CustomerName) => orders.OrderBy(o => o.CustomerName),
                nameof(Order.Status) => orders.OrderBy(o => o.Status),
                nameof(Order.Date) => orders.OrderBy(o => o.Date),
                nameof(Order.ItemCount) => orders.OrderBy(o => o.ItemCount),
                nameof(Order.TotalAmount) => orders.OrderBy(o => o.TotalAmount),
                _ => orders.OrderByDescending(o => o.Date)
            }
            : _sortColumn switch
            {
                nameof(Order.CustomerName) => orders.OrderByDescending(o => o.CustomerName),
                nameof(Order.Status) => orders.OrderByDescending(o => o.Status),
                nameof(Order.Date) => orders.OrderByDescending(o => o.Date),
                nameof(Order.ItemCount) => orders.OrderByDescending(o => o.ItemCount),
                nameof(Order.TotalAmount) => orders.OrderByDescending(o => o.TotalAmount),
                _ => orders.OrderByDescending(o => o.Date)
            };

        return ordered.ToList();
    }

    private void ApplySortGlyphs()
    {
        foreach (DataGridViewColumn column in _grid.Columns)
            column.HeaderCell.SortGlyphDirection = SortOrder.None;

        if (string.IsNullOrWhiteSpace(_sortColumn))
            return;

        var match = _grid.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => c.DataPropertyName == _sortColumn);
        if (match != null)
            match.HeaderCell.SortGlyphDirection = _sortOrder;
    }
}
