using App.Core.Interfaces;
using App.Core.Models;
using App.WindowsApp.Enums;
using App.WindowsApp.Forms;
using System.Linq;

namespace App.WindowsApp.Views;

public sealed class CustomersView : UserControl
{
    private readonly ICustomerService _customerService;
    private readonly BindingSource _bindingSource = new();
    private DataGridView _grid = null!;
    private string? _sortColumn;
    private SortOrder _sortOrder = SortOrder.None;

    public CustomersView(ICustomerService customerService)
    {
        _customerService = customerService;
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

        btnAdd.Click += (_, _) => AddCustomer();
        btnEdit.Click += (_, _) => EditCustomer();
        btnView.Click += (_, _) => ViewCustomer();
        btnDelete.Click += (_, _) => DeleteCustomer();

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
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Name", Width = 200 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Phone", HeaderText = "Phone", Width = 140 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "Email", Width = 220 });

        _grid.ColumnHeaderMouseClick += Grid_ColumnHeaderMouseClick;
        _grid.DataSource = _bindingSource;

        Controls.Add(_grid);
        Controls.Add(toolStrip);
    }

    private void RefreshGrid()
    {
        _bindingSource.DataSource = ApplySort(_customerService.GetAll());
        ApplySortGlyphs();
    }

    private Customer? GetSelectedCustomer()
    {
        return _bindingSource.Current as Customer;
    }

    private void AddCustomer()
    {
        using var form = new CustomerForm(FormMode.Add, null, _customerService);
        if (form.ShowDialog() == DialogResult.OK)
            RefreshGrid();
    }

    private void EditCustomer()
    {
        var selected = GetSelectedCustomer();
        if (selected == null)
        {
            MessageBox.Show("Select a customer first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new CustomerForm(FormMode.Edit, selected, _customerService);
        if (form.ShowDialog() == DialogResult.OK)
            RefreshGrid();
    }

    private void ViewCustomer()
    {
        var selected = GetSelectedCustomer();
        if (selected == null)
        {
            MessageBox.Show("Select a customer first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new CustomerForm(FormMode.View, selected, _customerService);
        form.ShowDialog();
    }

    private void DeleteCustomer()
    {
        var selected = GetSelectedCustomer();
        if (selected == null)
        {
            MessageBox.Show("Select a customer first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var result = MessageBox.Show("Delete selected customer?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result != DialogResult.Yes)
            return;

        _customerService.Delete(selected.Id);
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

    private List<Customer> ApplySort(List<Customer> customers)
    {
        if (string.IsNullOrWhiteSpace(_sortColumn) || _sortOrder == SortOrder.None)
            return customers;

        var ordered = _sortOrder == SortOrder.Ascending
            ? _sortColumn switch
            {
                nameof(Customer.Name) => customers.OrderBy(c => c.Name),
                nameof(Customer.Phone) => customers.OrderBy(c => c.Phone),
                nameof(Customer.Email) => customers.OrderBy(c => c.Email),
                _ => customers.OrderBy(c => c.Name)
            }
            : _sortColumn switch
            {
                nameof(Customer.Name) => customers.OrderByDescending(c => c.Name),
                nameof(Customer.Phone) => customers.OrderByDescending(c => c.Phone),
                nameof(Customer.Email) => customers.OrderByDescending(c => c.Email),
                _ => customers.OrderByDescending(c => c.Name)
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
