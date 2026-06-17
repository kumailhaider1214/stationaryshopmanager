using System.ComponentModel;
using App.Core.Enums;
using App.Core.Interfaces;
using App.Core.Models;
using App.WindowsApp.Enums;

namespace App.WindowsApp.Forms;

public sealed class OrderForm : Form
{
    private readonly IOrderService _orderService;
    private readonly ICustomerService _customerService;
    private readonly IProductService _productService;
    private readonly FormMode _mode;
    private Order _order;

    private ComboBox _cmbCustomer = null!;
    private ComboBox _cmbStatus = null!;
    private DateTimePicker _dtpDate = null!;
    private DataGridView _grid = null!;
    private ComboBox _cmbProduct = null!;
    private NumericUpDown _numQty = null!;
    private NumericUpDown _numUnitPrice = null!;
    private Button _btnAddItem = null!;
    private Button _btnRemoveItem = null!;
    private Button _btnSave = null!;
    private Button _btnCancel = null!;

    private readonly BindingSource _itemBindingSource = new();
    private BindingList<OrderItem> _items = new();

    public OrderForm(FormMode mode, Order? order, IOrderService orderService, ICustomerService customerService, IProductService productService)
    {
        _mode = mode;
        _orderService = orderService;
        _customerService = customerService;
        _productService = productService;
        _order = order != null ? Clone(order) : new Order();

        InitializeComponent();
        LoadData();
        ApplyMode();
    }

    private void InitializeComponent()
    {
        Text = _mode == FormMode.Add ? "Add Order" : _mode == FormMode.Edit ? "Edit Order" : "View Order";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Width = 720;
        Height = 560;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(12)
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var headerLayout = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 3,
            AutoSize = true,
            Dock = DockStyle.Top
        };
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));

        _cmbCustomer = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 240 };
        _cmbStatus = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
        _dtpDate = new DateTimePicker { Width = 180 };

        headerLayout.Controls.Add(new Label { Text = "Customer", AutoSize = true }, 0, 0);
        headerLayout.Controls.Add(_cmbCustomer, 1, 0);
        headerLayout.Controls.Add(new Label { Text = "Status", AutoSize = true }, 0, 1);
        headerLayout.Controls.Add(_cmbStatus, 1, 1);
        headerLayout.Controls.Add(new Label { Text = "Date", AutoSize = true }, 0, 2);
        headerLayout.Controls.Add(_dtpDate, 1, 2);

        var addItemPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true,
            WrapContents = false
        };

        _cmbProduct = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
        _numQty = new NumericUpDown { Minimum = 1, Maximum = 100000, Width = 80 };
        _numUnitPrice = new NumericUpDown { Minimum = 0, Maximum = 100000, DecimalPlaces = 2, Width = 100 };

        _btnAddItem = new Button { Text = "Add Item", Width = 90 };
        _btnRemoveItem = new Button { Text = "Remove Item", Width = 100 };

        _btnAddItem.Click += (_, _) => AddItem();
        _btnRemoveItem.Click += (_, _) => RemoveItem();

        addItemPanel.Controls.Add(new Label { Text = "Product", AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
        addItemPanel.Controls.Add(_cmbProduct);
        addItemPanel.Controls.Add(new Label { Text = "Qty", AutoSize = true, Padding = new Padding(12, 6, 0, 0) });
        addItemPanel.Controls.Add(_numQty);
        addItemPanel.Controls.Add(new Label { Text = "Price", AutoSize = true, Padding = new Padding(12, 6, 0, 0) });
        addItemPanel.Controls.Add(_numUnitPrice);
        addItemPanel.Controls.Add(_btnAddItem);
        addItemPanel.Controls.Add(_btnRemoveItem);

        _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false
        };

        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Product", Width = 240 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Qty", HeaderText = "Qty", Width = 60 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Unit Price", Width = 90, DefaultCellStyle = new DataGridViewCellStyle { Format = "0.00" } });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LineTotal", HeaderText = "Line Total", Width = 90, DefaultCellStyle = new DataGridViewCellStyle { Format = "0.00" } });

        _grid.DataSource = _itemBindingSource;

        _btnSave = new Button { Text = "Save", Width = 90 };
        _btnCancel = new Button { Text = "Cancel", Width = 90 };

        _btnSave.Click += (_, _) => SaveAndClose();
        _btnCancel.Click += (_, _) => Close();

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true
        };
        buttonPanel.Controls.Add(_btnCancel);
        buttonPanel.Controls.Add(_btnSave);

        root.Controls.Add(headerLayout, 0, 0);
        root.Controls.Add(addItemPanel, 0, 1);
        root.Controls.Add(_grid, 0, 2);
        root.Controls.Add(buttonPanel, 0, 3);

        Controls.Add(root);

        AcceptButton = _btnSave;
        CancelButton = _btnCancel;
    }

    private void LoadData()
    {
        var customers = _customerService.GetAll();
        _cmbCustomer.DataSource = customers;
        _cmbCustomer.DisplayMember = "Name";
        _cmbCustomer.ValueMember = "Id";

        var products = _productService.GetAll();
        _cmbProduct.DataSource = products;
        _cmbProduct.DisplayMember = "Name";
        _cmbProduct.ValueMember = "Id";

        _cmbStatus.DataSource = Enum.GetValues(typeof(OrderStatusEnum));

        if (_order.CustomerId.HasValue)
            _cmbCustomer.SelectedValue = _order.CustomerId.Value;

        _cmbStatus.SelectedItem = _order.Status;
        _dtpDate.Value = _order.Date;

        _items = new BindingList<OrderItem>(_order.Items.ToList());
        _itemBindingSource.DataSource = _items;

        _cmbProduct.SelectedIndexChanged += (_, _) => UpdatePriceFromProduct();
        UpdatePriceFromProduct();
    }

    private void ApplyMode()
    {
        if (_mode == FormMode.View)
        {
            _btnSave.Visible = false;
            _cmbCustomer.Enabled = false;
            _cmbStatus.Enabled = false;
            _dtpDate.Enabled = false;
            _cmbProduct.Enabled = false;
            _numQty.Enabled = false;
            _numUnitPrice.Enabled = false;
            _btnAddItem.Enabled = false;
            _btnRemoveItem.Enabled = false;
            return;
        }

        _btnSave.Text = _mode == FormMode.Edit ? "Update" : "Save";
    }

    private void UpdatePriceFromProduct()
    {
        if (_cmbProduct.SelectedItem is Product product)
        {
            var price = product.Price;
            if (price < _numUnitPrice.Minimum)
                price = _numUnitPrice.Minimum;
            if (price > _numUnitPrice.Maximum)
                price = _numUnitPrice.Maximum;

            _numUnitPrice.Value = price;
        }
    }

    private void AddItem()
    {
        if (_cmbProduct.SelectedItem is not Product product)
        {
            MessageBox.Show("Select a product first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var item = new OrderItem
        {
            ProductId = product.Id,
            ProductName = product.Name,
            Qty = (int)_numQty.Value,
            UnitPrice = _numUnitPrice.Value
        };

        _items.Add(item);
    }

    private void RemoveItem()
    {
        if (_grid.CurrentRow?.DataBoundItem is OrderItem item)
            _items.Remove(item);
    }

    private void SaveAndClose()
    {
        ShowSoftWarnings();
        UpdateModelFromControls();

        if (_mode == FormMode.Add)
            _orderService.Add(_order);
        else if (_mode == FormMode.Edit)
            _orderService.Update(_order);

        DialogResult = DialogResult.OK;
        Close();
    }

    private void ShowSoftWarnings()
    {
        var warnings = new List<string>();
        if (_cmbCustomer.SelectedItem == null)
            warnings.Add("No customer selected.");
        if (_items.Count == 0)
            warnings.Add("No order items added.");

        if (warnings.Count > 0)
        {
            MessageBox.Show(string.Join("\n", warnings), "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void UpdateModelFromControls()
    {
        var customer = _cmbCustomer.SelectedItem as Customer;
        _order.CustomerId = customer?.Id;
        _order.CustomerName = customer?.Name ?? string.Empty;
        _order.Status = _cmbStatus.SelectedItem is OrderStatusEnum status ? status : OrderStatusEnum.Pending;
        _order.Date = _dtpDate.Value;
        _order.Items = _items.ToList();
    }

    private static Order Clone(Order order)
    {
        return new Order
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            CustomerName = order.CustomerName,
            Status = order.Status,
            Date = order.Date,
            Items = order.Items.Select(CloneItem).ToList()
        };
    }

    private static OrderItem CloneItem(OrderItem item)
    {
        return new OrderItem
        {
            Id = item.Id,
            ProductId = item.ProductId,
            ProductName = item.ProductName,
            Qty = item.Qty,
            UnitPrice = item.UnitPrice
        };
    }
}
