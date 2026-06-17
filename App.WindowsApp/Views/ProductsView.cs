using App.Core.Enums;
using App.Core.Interfaces;
using App.Core.Models;
using App.WindowsApp.Enums;
using App.WindowsApp.Forms;
using System.Linq;

namespace App.WindowsApp.Views;

public sealed class ProductsView : UserControl
{
    private readonly IProductService _productService;
    private readonly BindingSource _bindingSource = new();
    private DataGridView _grid = null!;
    private ComboBox _cmbCategory = null!;
    private CheckBox _chkFilter = null!;
    private TextBox _txtSearch = null!;
    private string? _sortColumn;
    private SortOrder _sortOrder = SortOrder.None;

    public ProductsView(IProductService productService)
    {
        _productService = productService;
        InitializeComponent();
        Load += async (_, _) => await RefreshGridAsync();
    }

    private void InitializeComponent()
    {
        Dock = DockStyle.Fill;

        var toolStrip = new ToolStrip();
        var btnAdd = new ToolStripButton("Add");
        var btnEdit = new ToolStripButton("Edit");
        var btnView = new ToolStripButton("View");
        var btnDelete = new ToolStripButton("Delete");

        btnAdd.Click += (_, _) => AddProduct();
        btnEdit.Click += (_, _) => EditProduct();
        btnView.Click += (_, _) => ViewProduct();
        btnDelete.Click += (_, _) => DeleteProduct();

        toolStrip.Items.AddRange(new ToolStripItem[] { btnAdd, btnEdit, btnView, btnDelete });

        var filterPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 42,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false
        };

        _txtSearch = new TextBox { Width = 180 };
        _chkFilter = new CheckBox { Text = "Filter by Category", AutoSize = true, Padding = new Padding(4, 8, 0, 0) };
        _cmbCategory = new ComboBox { Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbCategory.DataSource = Enum.GetValues(typeof(ProductCategoryEnum));

        _txtSearch.TextChanged += async (_, _) => await RefreshGridAsync();
        _chkFilter.CheckedChanged += async (_, _) => await RefreshGridAsync();
        _cmbCategory.SelectedIndexChanged += async (_, _) => await RefreshGridAsync();

        filterPanel.Controls.Add(new Label { Text = "Search", AutoSize = true, Padding = new Padding(4, 8, 0, 0) });
        filterPanel.Controls.Add(_txtSearch);
        filterPanel.Controls.Add(_chkFilter);
        filterPanel.Controls.Add(_cmbCategory);

        _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AllowUserToOrderColumns = false
        };

        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Id", Visible = false });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Name", Width = 200 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Category", HeaderText = "Category", Width = 140 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Price", HeaderText = "Price", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = "0.00" } });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StockQty", HeaderText = "Stock", Width = 80 });

        _grid.ColumnHeaderMouseClick += Grid_ColumnHeaderMouseClick;
        _grid.DataSource = _bindingSource;

        Controls.Add(_grid);
        Controls.Add(filterPanel);
        Controls.Add(toolStrip);
    }

    private async Task RefreshGridAsync()
    {
        ProductCategoryEnum? category = null;
        if (_chkFilter.Checked && _cmbCategory.SelectedItem is ProductCategoryEnum selected)
            category = selected;

        var products = await _productService.GetAllAsync(category);
        var search = _txtSearch.Text.Trim();

        if (!string.IsNullOrWhiteSpace(search))
        {
            products = products
                .Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                         || p.Category.ToString().Contains(search, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        _bindingSource.DataSource = ApplySort(products);
        ApplySortGlyphs();
    }

    private Product? GetSelectedProduct()
    {
        return _bindingSource.Current as Product;
    }

    private void AddProduct()
    {
        using var form = new ProductForm(FormMode.Add, null, _productService);
        if (form.ShowDialog() == DialogResult.OK)
            _ = RefreshGridAsync();
    }

    private void EditProduct()
    {
        var selected = GetSelectedProduct();
        if (selected == null)
        {
            MessageBox.Show("Select a product first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new ProductForm(FormMode.Edit, selected, _productService);
        if (form.ShowDialog() == DialogResult.OK)
            _ = RefreshGridAsync();
    }

    private void ViewProduct()
    {
        var selected = GetSelectedProduct();
        if (selected == null)
        {
            MessageBox.Show("Select a product first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new ProductForm(FormMode.View, selected, _productService);
        form.ShowDialog();
    }

    private void DeleteProduct()
    {
        var selected = GetSelectedProduct();
        if (selected == null)
        {
            MessageBox.Show("Select a product first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var result = MessageBox.Show("Delete selected product?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result != DialogResult.Yes)
            return;

        _productService.Delete(selected.Id);
        _ = RefreshGridAsync();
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

        _ = RefreshGridAsync();
    }

    private List<Product> ApplySort(List<Product> products)
    {
        if (string.IsNullOrWhiteSpace(_sortColumn) || _sortOrder == SortOrder.None)
            return products;

        var ordered = _sortOrder == SortOrder.Ascending
            ? _sortColumn switch
            {
                nameof(Product.Name) => products.OrderBy(p => p.Name),
                nameof(Product.Category) => products.OrderBy(p => p.Category),
                nameof(Product.Price) => products.OrderBy(p => p.Price),
                nameof(Product.StockQty) => products.OrderBy(p => p.StockQty),
                _ => products.OrderBy(p => p.Name)
            }
            : _sortColumn switch
            {
                nameof(Product.Name) => products.OrderByDescending(p => p.Name),
                nameof(Product.Category) => products.OrderByDescending(p => p.Category),
                nameof(Product.Price) => products.OrderByDescending(p => p.Price),
                nameof(Product.StockQty) => products.OrderByDescending(p => p.StockQty),
                _ => products.OrderByDescending(p => p.Name)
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
