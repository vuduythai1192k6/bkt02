using System.ComponentModel;
using System.Globalization;
using System.Text;

namespace InventoryManager;

public class frmInventoryManager : Form
{
    private readonly TextBox txtProductId = new();
    private readonly TextBox txtProductName = new();
    private readonly ComboBox cboCategory = new();
    private readonly NumericUpDown numPrice = new();
    private readonly NumericUpDown numQuantity = new();
    private readonly PictureBox picProductImage = new();
    private readonly Button btnChooseImage = new();
    private readonly Button btnAdd = new();
    private readonly Button btnUpdate = new();
    private readonly Button btnDelete = new();
    private readonly Button btnClear = new();
    private readonly DataGridView dgvProducts = new();
    private readonly ErrorProvider errorProvider = new();
    private readonly BindingSource bindingSource = new();
    private readonly BindingList<Product> products = new();
    private readonly ToolStripStatusLabel statusInfo = new();
    private readonly ToolStripStatusLabel statusTime = new();
    private string selectedImagePath = "";

    public frmInventoryManager()
    {
        Text = "Quản lý kho và xuất báo cáo";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 1050;
        Height = 700;
        MinimumSize = new Size(850, 600);
        Font = new Font("Segoe UI", 9.5f);

        BuildInterface();
        ConfigureGrid();

        bindingSource.DataSource = products;
        dgvProducts.DataSource = bindingSource;

        products.ListChanged += (_, _) => UpdateStatus();
        dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;
        btnChooseImage.Click += (_, _) => ChooseImage();
        btnAdd.Click += BtnAdd_Click;
        btnUpdate.Click += BtnUpdate_Click;
        btnDelete.Click += BtnDelete_Click;
        btnClear.Click += (_, _) => ClearInputs();

        UpdateStatus();
    }

    private void BuildInterface()
    {
        var menu = new MenuStrip();
        var system = new ToolStripMenuItem("Hệ thống");
        var open = new ToolStripMenuItem("Mở file CSV", null, (_, _) => ImportCsv());
        var save = new ToolStripMenuItem("Lưu báo cáo CSV", null, (_, _) => ExportCsv());
        var exit = new ToolStripMenuItem("Thoát", null, (_, _) => Close());
        system.DropDownItems.AddRange(new ToolStripItem[] { open, save, new ToolStripSeparator(), exit });

        var tools = new ToolStripMenuItem("Công cụ");
        tools.DropDownItems.Add(new ToolStripMenuItem("Nhập CSV", null, (_, _) => ImportCsv()));
        tools.DropDownItems.Add(new ToolStripMenuItem("Xuất CSV", null, (_, _) => ExportCsv()));
        menu.Items.AddRange(new ToolStripItem[] { system, tools });
        MainMenuStrip = menu;
        Controls.Add(menu);

        var toolStrip = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };
        toolStrip.Items.Add(new ToolStripButton("Nhập CSV", null, (_, _) => ImportCsv()));
        toolStrip.Items.Add(new ToolStripButton("Xuất CSV", null, (_, _) => ExportCsv()));
        toolStrip.Items.Add(new ToolStripSeparator());
        toolStrip.Items.Add(new ToolStripButton("Thêm mới", null, (_, _) => BtnAdd_Click(this, EventArgs.Empty)));
        toolStrip.Items.Add(new ToolStripButton("Làm mới", null, (_, _) => ClearInputs()));
        Controls.Add(toolStrip);

        var status = new StatusStrip();
        status.Items.Add(statusInfo);
        status.Items.Add(new ToolStripStatusLabel { Spring = true });
        status.Items.Add(statusTime);
        Controls.Add(status);

        var main = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(10)
        };
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 245));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(main);
        main.BringToFront();

        var group = new GroupBox { Text = "Thông tin sản phẩm", Dock = DockStyle.Fill };
        main.Controls.Add(group, 0, 0);

        var input = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 4,
            Padding = new Padding(8)
        };
        input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
        input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
        input.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        for (int i = 0; i < 4; i++) input.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
        group.Controls.Add(input);

        AddField(input, "Mã sản phẩm:", txtProductId, 0, 0);
        AddField(input, "Tên sản phẩm:", txtProductName, 2, 0);
        AddField(input, "Loại sản phẩm:", cboCategory, 0, 1);
        AddField(input, "Đơn giá:", numPrice, 2, 1);
        AddField(input, "Số lượng:", numQuantity, 0, 2);

        var imagePanel = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        picProductImage.Width = 105;
        picProductImage.Height = 75;
        picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
        picProductImage.BorderStyle = BorderStyle.FixedSingle;
        btnChooseImage.Text = "Chọn ảnh";
        btnChooseImage.Width = 85;
        btnChooseImage.Height = 30;
        imagePanel.Controls.Add(picProductImage);
        imagePanel.Controls.Add(btnChooseImage);
        input.Controls.Add(new Label { Text = "Ảnh sản phẩm:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 2, 2);
        input.Controls.Add(imagePanel, 3, 2);

        txtProductId.ReadOnly = true;
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategory.Items.AddRange(new object[] { "Thiết bị điện", "Dây điện", "Đèn", "Công tắc", "Khác" });
        numPrice.Maximum = 1000000000;
        numPrice.Minimum = 0;
        numPrice.ThousandsSeparator = true;
        numPrice.DecimalPlaces = 0;
        numQuantity.Minimum = 0;
        numQuantity.Maximum = 100000;

        var note = new Label
        {
            Text = "Ảnh được lưu theo đường dẫn trên máy tính.",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        input.Controls.Add(note, 1, 3);
        input.SetColumnSpan(note, 3);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill };
        ConfigureButton(btnAdd, "Thêm mới");
        ConfigureButton(btnUpdate, "Cập nhật");
        ConfigureButton(btnDelete, "Xóa");
        ConfigureButton(btnClear, "Làm mới / Hủy");
        buttons.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
        main.Controls.Add(buttons, 0, 1);

        dgvProducts.Dock = DockStyle.Fill;
        main.Controls.Add(dgvProducts, 0, 2);
    }

    private static void AddField(TableLayoutPanel panel, string label, Control control, int col, int row)
    {
        panel.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, col, row);
        control.Dock = DockStyle.Fill;
        panel.Controls.Add(control, col + 1, row);
    }

    private static void ConfigureButton(Button button, string text)
    {
        button.Text = text;
        button.Width = 125;
        button.Height = 34;
        button.Margin = new Padding(4, 6, 10, 4);
    }

    private void ConfigureGrid()
    {
        dgvProducts.AutoGenerateColumns = false;
        dgvProducts.AllowUserToAddRows = false;
        dgvProducts.AllowUserToDeleteRows = false;
        dgvProducts.ReadOnly = true;
        dgvProducts.MultiSelect = false;
        dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProducts.RowHeadersVisible = false;
        dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvProducts.Columns.Clear();
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Product.ProductId), HeaderText = "Mã SP", FillWeight = 13 });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Product.ProductName), HeaderText = "Tên sản phẩm", FillWeight = 27 });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Product.Category), HeaderText = "Loại", FillWeight = 18 });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Product.Price), HeaderText = "Đơn giá", FillWeight = 18, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Product.Quantity), HeaderText = "Số lượng", FillWeight = 12 });
    }

    private bool ValidateInput()
    {
        errorProvider.Clear();
        bool valid = true;
        if (string.IsNullOrWhiteSpace(txtProductName.Text))
        {
            errorProvider.SetError(txtProductName, "Tên sản phẩm không được để trống.");
            valid = false;
        }
        if (cboCategory.SelectedIndex < 0)
        {
            errorProvider.SetError(cboCategory, "Vui lòng chọn loại sản phẩm.");
            valid = false;
        }
        if (numPrice.Value <= 0)
        {
            errorProvider.SetError(numPrice, "Đơn giá phải lớn hơn 0.");
            valid = false;
        }
        return valid;
    }

    private void ChooseImage()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Chọn ảnh sản phẩm",
            Filter = "Tệp hình ảnh (*.jpg;*.png;*.bmp)|*.jpg;*.png;*.bmp",
            Multiselect = false
        };
        if (dialog.ShowDialog() != DialogResult.OK) return;

        selectedImagePath = dialog.FileName;
        LoadProductImage(selectedImagePath);
    }

    private void LoadProductImage(string path)
    {
        if (!File.Exists(path))
        {
            picProductImage.Image = null;
            return;
        }

        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
        using var temp = Image.FromStream(stream);
        picProductImage.Image = new Bitmap(temp);
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (!ValidateInput()) return;
        products.Add(new Product
        {
            ProductId = GenerateId(),
            ProductName = txtProductName.Text.Trim(),
            Category = cboCategory.Text,
            Price = numPrice.Value,
            Quantity = (int)numQuantity.Value,
            ImagePath = selectedImagePath
        });
        ClearInputs();
    }

    private void BtnUpdate_Click(object? sender, EventArgs e)
    {
        if (bindingSource.Current is not Product selected)
        {
            MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật.");
            return;
        }
        if (!ValidateInput()) return;

        selected.ProductName = txtProductName.Text.Trim();
        selected.Category = cboCategory.Text;
        selected.Price = numPrice.Value;
        selected.Quantity = (int)numQuantity.Value;
        selected.ImagePath = selectedImagePath;
        bindingSource.ResetCurrentItem();
        ClearInputs();
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (bindingSource.Current is not Product selected)
        {
            MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.");
            return;
        }
        if (MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này không?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            products.Remove(selected);
            ClearInputs();
        }
    }

    private void DgvProducts_SelectionChanged(object? sender, EventArgs e)
    {
        if (bindingSource.Current is not Product selected) return;
        txtProductId.Text = selected.ProductId;
        txtProductName.Text = selected.ProductName;
        cboCategory.SelectedItem = selected.Category;
        numPrice.Value = Math.Min(numPrice.Maximum, selected.Price);
        numQuantity.Value = Math.Min(numQuantity.Maximum, selected.Quantity);
        selectedImagePath = selected.ImagePath;
        LoadProductImage(selectedImagePath);
        errorProvider.Clear();
    }

    private void ClearInputs()
    {
        dgvProducts.ClearSelection();
        txtProductId.Text = GenerateId();
        txtProductName.Clear();
        cboCategory.SelectedIndex = -1;
        numPrice.Value = 0;
        numQuantity.Value = 0;
        selectedImagePath = "";
        picProductImage.Image = null;
        errorProvider.Clear();
        txtProductName.Focus();
    }

    private string GenerateId() => "SP" + (products.Count + 1).ToString("D3");

    private void UpdateStatus()
    {
        int totalQuantity = products.Sum(p => p.Quantity);
        decimal totalValue = products.Sum(p => p.Price * p.Quantity);
        statusInfo.Text = $"Tổng sản phẩm: {products.Count} | Tổng số lượng: {totalQuantity} | Tổng giá trị kho: {totalValue:N0} đ";
        statusTime.Text = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
    }

    private void ExportCsv()
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Lưu báo cáo kho",
            Filter = "CSV (*.csv)|*.csv",
            FileName = "BaoCaoKho.csv"
        };
        if (dialog.ShowDialog() != DialogResult.OK) return;

        using var writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(true));
        writer.WriteLine("MaSanPham;TenSanPham;LoaiSanPham;DonGia;SoLuong;DuongDanAnh");
        foreach (var p in products)
        {
            writer.WriteLine(string.Join(";", new[]
            {
                Csv(p.ProductId), Csv(p.ProductName), Csv(p.Category),
                Csv(p.Price.ToString(CultureInfo.InvariantCulture)),
                Csv(p.Quantity.ToString()), Csv(p.ImagePath)
            }));
        }
        MessageBox.Show("Xuất báo cáo CSV thành công.");
    }

    private void ImportCsv()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Chọn file CSV",
            Filter = "CSV (*.csv)|*.csv",
            Multiselect = false
        };
        if (dialog.ShowDialog() != DialogResult.OK) return;

        try
        {
            var lines = File.ReadAllLines(dialog.FileName, Encoding.UTF8);
            var imported = new List<Product>();
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                var fields = ParseCsvLine(lines[i]);
                if (fields.Count < 5) continue;

                if (!decimal.TryParse(fields[3], NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price))
                    decimal.TryParse(fields[3], out price);
                if (!int.TryParse(fields[4], out int quantity)) quantity = 0;

                imported.Add(new Product
                {
                    ProductId = fields[0],
                    ProductName = fields[1],
                    Category = fields[2],
                    Price = Math.Max(0, price),
                    Quantity = Math.Max(0, quantity),
                    ImagePath = fields.Count > 5 ? fields[5] : ""
                });
            }

            products.Clear();
            foreach (var p in imported) products.Add(p);
            ClearInputs();
            MessageBox.Show($"Đã nhập {imported.Count} sản phẩm từ file CSV.");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không thể đọc file CSV: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string Csv(string value)
    {
        value ??= "";
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    private static List<string> ParseCsvLine(string line)
    {
        var result = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                }
                else inQuotes = !inQuotes;
            }
            else if (c == ';' && !inQuotes)
            {
                result.Add(current.ToString());
                current.Clear();
            }
            else current.Append(c);
        }
        result.Add(current.ToString());
        return result;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        var result = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình không?", "Xác nhận thoát",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result == DialogResult.No)
        {
            e.Cancel = true;
            return;
        }
        base.OnFormClosing(e);
    }
}
