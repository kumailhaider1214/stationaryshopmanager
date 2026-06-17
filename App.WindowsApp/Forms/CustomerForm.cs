using App.Core.Interfaces;
using App.Core.Models;
using App.WindowsApp.Enums;

namespace App.WindowsApp.Forms;

public sealed class CustomerForm : Form
{
    private readonly ICustomerService _customerService;
    private readonly FormMode _mode;
    private Customer _customer;

    private TextBox _txtName = null!;
    private TextBox _txtPhone = null!;
    private TextBox _txtEmail = null!;
    private Button _btnSave = null!;
    private Button _btnCancel = null!;

    public CustomerForm(FormMode mode, Customer? customer, ICustomerService customerService)
    {
        _mode = mode;
        _customerService = customerService;
        _customer = customer != null ? Clone(customer) : new Customer();

        InitializeComponent();
        LoadData();
        ApplyMode();
    }

    private void InitializeComponent()
    {
        Text = _mode == FormMode.Add ? "Add Customer" : _mode == FormMode.Edit ? "Edit Customer" : "View Customer";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Width = 420;
        Height = 280;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            RowCount = 3,
            Padding = new Padding(12),
            AutoSize = true
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));

        _txtName = new TextBox { Width = 220 };
        _txtPhone = new TextBox { Width = 220 };
        _txtEmail = new TextBox { Width = 220 };

        layout.Controls.Add(new Label { Text = "Name", AutoSize = true }, 0, 0);
        layout.Controls.Add(_txtName, 1, 0);
        layout.Controls.Add(new Label { Text = "Phone", AutoSize = true }, 0, 1);
        layout.Controls.Add(_txtPhone, 1, 1);
        layout.Controls.Add(new Label { Text = "Email", AutoSize = true }, 0, 2);
        layout.Controls.Add(_txtEmail, 1, 2);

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
        _txtName.Text = _customer.Name;
        _txtPhone.Text = _customer.Phone;
        _txtEmail.Text = _customer.Email;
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
        _txtPhone.ReadOnly = readOnly;
        _txtEmail.ReadOnly = readOnly;
    }

    private void SaveAndClose()
    {
        ShowSoftWarnings();
        UpdateModelFromControls();

        if (_mode == FormMode.Add)
            _customerService.Add(_customer);
        else if (_mode == FormMode.Edit)
            _customerService.Update(_customer);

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
        _customer.Name = _txtName.Text.Trim();
        _customer.Phone = _txtPhone.Text.Trim();
        _customer.Email = _txtEmail.Text.Trim();
    }

    private static Customer Clone(Customer customer)
    {
        return new Customer
        {
            Id = customer.Id,
            Name = customer.Name,
            Phone = customer.Phone,
            Email = customer.Email
        };
    }
}
