using App.Core.Enums;
using App.Core.Interfaces;
using App.Core.Models;
using App.WindowsApp.Enums;

namespace App.WindowsApp.Forms;

public sealed class ProductForm : Form
{
    private readonly IProductService _productService;
    private readonly FormMode _mode;
    private Product _product;

    private TextBox _txtName = null!;
    private ComboBox _cmbCategory = null!;
    private NumericUpDown _numPrice = null!;
    private NumericUpDown _numStock = null!;
    private Button _btnSave = null!;
    private Button _btnCancel = null!;

    public ProductForm(FormMode mode, Product? product, IProductService productService)
    {
        _mode = mode;
        _productService = productService;
        _product = product != null ? Clone(product) : new Product();

        InitializeComponent();
        LoadData();
        ApplyMode();
    }

    private void InitializeComponent()
    {
        Text = _mode == FormMode.Add ? "Add Product" : _mode == FormMode.Edit ? "Edit Product" : "View Product";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Width = 420;
        Height = 300;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            RowCount = 4,
            Padding = new Padding(12),
            AutoSize = true
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));

        _txtName = new TextBox { Width = 200 };
        _cmbCategory = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
        _cmbCategory.DataSource = Enum.GetValues(typeof(ProductCategoryEnum));

        _numPrice = new NumericUpDown { DecimalPlaces = 2, Minimum = 0, Maximum = 100000, Width = 200 };
        _numStock = new NumericUpDown { Minimum = 0, Maximum = 100000, Width = 200 };

        layout.Controls.Add(new Label { Text = "Name", AutoSize = true }, 0, 0);
        layout.Controls.Add(_txtName, 1, 0);
        layout.Controls.Add(new Label { Text = "Category", AutoSize = true }, 0, 1);
        layout.Controls.Add(_cmbCategory, 1, 1);
        layout.Controls.Add(new Label { Text = "Price", AutoSize = true }, 0, 2);
        layout.Controls.Add(_numPrice, 1, 2);
        layout.Controls.Add(new Label { Text = "Stock", AutoSize = true }, 0, 3);
        layout.Controls.Add(_numStock, 1, 3);

        _btnSave = new Button { Text = "Save", Width = 90 };
        _btnCancel = new Button { Text = "Cancel", Width = 90 };

        _btnSave.Click += (_, _) => SaveAndClose();
        _btnCancel.Click += (_, _) => Close();

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Height = 45,
            Padding = new Padding(12)
        };
        buttonPanel.Controls.Add(_btnCancel);
        buttonPanel.Controls.Add(_btnSave);

        Controls.Add(buttonPanel);
        Controls.Add(layout);

        AcceptButton = _btnSave;
        CancelButton = _btnCancel;
    }

    private void LoadData()
    {
        _txtName.Text = _product.Name;
        _cmbCategory.SelectedItem = _product.Category;
        _numPrice.Value = Clamp(_product.Price, _numPrice.Minimum, _numPrice.Maximum);
        _numStock.Value = Clamp(_product.StockQty, _numStock.Minimum, _numStock.Maximum);
    }

    private void ApplyMode()
    {
        if (_mode == FormMode.View)
        {
            _btnSave.Visible = false;
            SetReadOnly(true);
            return;
        }

        _btnSave.Text = _mode == FormMode.Edit ? "Update" : "Save";
    }

    private void SetReadOnly(bool readOnly)
    {
        _txtName.ReadOnly = readOnly;
        _cmbCategory.Enabled = !readOnly;
        _numPrice.Enabled = !readOnly;
        _numStock.Enabled = !readOnly;
    }

    private void SaveAndClose()
    {
        ShowSoftWarnings();
        UpdateModelFromControls();

        if (_mode == FormMode.Add)
            _productService.Add(_product);
        else if (_mode == FormMode.Edit)
            _productService.Update(_product);

        DialogResult = DialogResult.OK;
        Close();
    }

    private void ShowSoftWarnings()
    {
        if (string.IsNullOrWhiteSpace(_txtName.Text))
        {
            MessageBox.Show("Name is empty. Saving allowed.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void UpdateModelFromControls()
    {
        _product.Name = _txtName.Text.Trim();
        if (_cmbCategory.SelectedItem is ProductCategoryEnum category)
            _product.Category = category;

        _product.Price = _numPrice.Value;
        _product.StockQty = (int)_numStock.Value;
    }

    private static Product Clone(Product product)
    {
        return new Product
        {
            Id = product.Id,
            Name = product.Name,
            Category = product.Category,
            Price = product.Price,
            StockQty = product.StockQty
        };
    }

    private static decimal Clamp(decimal value, decimal min, decimal max)
    {
        if (value < min)
            return min;
        if (value > max)
            return max;
        return value;
    }
}
