using System.ComponentModel;

namespace DeviceManager;

public class frmDeviceManager : Form
{
    private readonly TextBox txtDeviceId = new();
    private readonly TextBox txtDeviceName = new();
    private readonly ComboBox cboCategory = new();
    private readonly NumericUpDown txtPrice = new();
    private readonly NumericUpDown numQuantity = new();
    private readonly Button btnAdd = new();
    private readonly Button btnUpdate = new();
    private readonly Button btnDelete = new();
    private readonly Button btnClear = new();
    private readonly DataGridView dgvDevices = new();
    private readonly ErrorProvider errorProvider = new();
    private readonly BindingSource bindingSource = new();
    private readonly BindingList<Device> devices = new();

    public frmDeviceManager()
    {
        Text = "Quản lý danh mục thiết bị điện";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 900;
        Height = 620;
        MinimumSize = new Size(760, 520);
        Font = new Font("Segoe UI", 10);
        BuildInterface();
        ConfigureGrid();
        bindingSource.DataSource = devices;
        dgvDevices.DataSource = bindingSource;
        dgvDevices.SelectionChanged += DgvDevices_SelectionChanged;
        btnAdd.Click += BtnAdd_Click;
        btnUpdate.Click += BtnUpdate_Click;
        btnDelete.Click += BtnDelete_Click;
        btnClear.Click += (_, _) => ClearInputs();
    }

    private void BuildInterface()
    {
        var main = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(12)
        };
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 205));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(main);

        var group = new GroupBox { Text = "Thông tin thiết bị", Dock = DockStyle.Fill };
        var input = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 3,
            Padding = new Padding(10)
        };
        input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
        input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
        input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        for (int i = 0; i < 3; i++) input.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
        group.Controls.Add(input);
        main.Controls.Add(group, 0, 0);

        AddField(input, "Mã thiết bị:", txtDeviceId, 0, 0);
        AddField(input, "Tên thiết bị:", txtDeviceName, 2, 0);
        AddField(input, "Loại thiết bị:", cboCategory, 0, 1);
        AddField(input, "Đơn giá:", txtPrice, 2, 1);
        AddField(input, "Số lượng tồn:", numQuantity, 0, 2);

        txtDeviceId.ReadOnly = true;
        txtDeviceId.Text = GenerateId();
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategory.Items.AddRange(new object[] { "Thiết bị điện", "Dây điện", "Đèn", "Công tắc", "Khác" });
        cboCategory.SelectedIndex = -1;
        txtPrice.DecimalPlaces = 0;
        txtPrice.Maximum = 1000000000;
        txtPrice.Minimum = 0;
        txtPrice.ThousandsSeparator = true;
        numQuantity.Minimum = 0;
        numQuantity.Maximum = 100000;

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
        ConfigureButton(btnAdd, "Thêm mới");
        ConfigureButton(btnUpdate, "Cập nhật");
        ConfigureButton(btnDelete, "Xóa");
        ConfigureButton(btnClear, "Làm mới / Hủy");
        buttons.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
        main.Controls.Add(buttons, 0, 1);

        dgvDevices.Dock = DockStyle.Fill;
        main.Controls.Add(dgvDevices, 0, 2);
    }

    private static void AddField(TableLayoutPanel panel, string label, Control control, int column, int row)
    {
        var lbl = new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        control.Dock = DockStyle.Fill;
        panel.Controls.Add(lbl, column, row);
        panel.Controls.Add(control, column + 1, row);
    }

    private static void ConfigureButton(Button button, string text)
    {
        button.Text = text;
        button.Width = 125;
        button.Height = 36;
        button.Margin = new Padding(4, 7, 12, 4);
    }

    private void ConfigureGrid()
    {
        dgvDevices.AutoGenerateColumns = false;
        dgvDevices.AllowUserToAddRows = false;
        dgvDevices.AllowUserToDeleteRows = false;
        dgvDevices.ReadOnly = true;
        dgvDevices.MultiSelect = false;
        dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDevices.RowHeadersVisible = false;
        dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDevices.Columns.Clear();
        dgvDevices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Device.DeviceId), HeaderText = "Mã thiết bị", FillWeight = 18 });
        dgvDevices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Device.DeviceName), HeaderText = "Tên thiết bị", FillWeight = 28 });
        dgvDevices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Device.Category), HeaderText = "Loại thiết bị", FillWeight = 20 });
        dgvDevices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Device.Price), HeaderText = "Đơn giá", FillWeight = 18, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
        dgvDevices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Device.Quantity), HeaderText = "Số lượng", FillWeight = 16 });
    }

    private bool ValidateInput()
    {
        errorProvider.Clear();
        bool valid = true;
        if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
        {
            errorProvider.SetError(txtDeviceName, "Tên thiết bị không được để trống.");
            valid = false;
        }
        if (cboCategory.SelectedIndex < 0)
        {
            errorProvider.SetError(cboCategory, "Vui lòng chọn loại thiết bị.");
            valid = false;
        }
        if (txtPrice.Value <= 0)
        {
            errorProvider.SetError(txtPrice, "Đơn giá phải lớn hơn 0.");
            valid = false;
        }
        return valid;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (!ValidateInput()) return;
        devices.Add(new Device
        {
            DeviceId = txtDeviceId.Text,
            DeviceName = txtDeviceName.Text.Trim(),
            Category = cboCategory.Text,
            Price = txtPrice.Value,
            Quantity = (int)numQuantity.Value
        });
        ClearInputs();
    }

    private void BtnUpdate_Click(object? sender, EventArgs e)
    {
        if (bindingSource.Current is not Device selected)
        {
            MessageBox.Show("Vui lòng chọn thiết bị cần cập nhật.");
            return;
        }
        if (!ValidateInput()) return;
        selected.DeviceName = txtDeviceName.Text.Trim();
        selected.Category = cboCategory.Text;
        selected.Price = txtPrice.Value;
        selected.Quantity = (int)numQuantity.Value;
        bindingSource.ResetCurrentItem();
        ClearInputs();
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (bindingSource.Current is not Device selected)
        {
            MessageBox.Show("Vui lòng chọn thiết bị cần xóa.");
            return;
        }
        if (MessageBox.Show("Bạn có chắc muốn xóa thiết bị này không?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            devices.Remove(selected);
            ClearInputs();
        }
    }

    private void DgvDevices_SelectionChanged(object? sender, EventArgs e)
    {
        if (bindingSource.Current is not Device selected) return;
        txtDeviceId.Text = selected.DeviceId;
        txtDeviceName.Text = selected.DeviceName;
        cboCategory.SelectedItem = selected.Category;
        txtPrice.Value = Math.Min(txtPrice.Maximum, selected.Price);
        numQuantity.Value = Math.Min(numQuantity.Maximum, selected.Quantity);
        errorProvider.Clear();
    }

    private void ClearInputs()
    {
        dgvDevices.ClearSelection();
        txtDeviceId.Text = GenerateId();
        txtDeviceName.Clear();
        cboCategory.SelectedIndex = -1;
        txtPrice.Value = 0;
        numQuantity.Value = 0;
        errorProvider.Clear();
        txtDeviceName.Focus();
    }

    private string GenerateId() => "TB" + (devices.Count + 1).ToString("D3");
}
