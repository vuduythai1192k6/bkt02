namespace SupermarketMDI;
public class frmProductCatalog : Form
{
    TextBox id=new(), nameBox=new();
    ComboBox category=new();
    NumericUpDown price=new(), quantity=new();
    DataGridView grid=new();
    BindingSource source=new();
    ErrorProvider errors=new();
    Button add=new(){Text="Thêm"}, update=new(){Text="Cập nhật"}, delete=new(){Text="Xóa"}, clear=new(){Text="Làm mới"};

    public frmProductCatalog()
    {
        Text="Danh mục sản phẩm"; Width=850; Height=550; MinimumSize=new Size(700,450);
        var main=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(10),RowCount=3,ColumnCount=1};
        main.RowStyles.Add(new RowStyle(SizeType.Absolute,165)); main.RowStyles.Add(new RowStyle(SizeType.Absolute,45)); main.RowStyles.Add(new RowStyle(SizeType.Percent,100)); Controls.Add(main);
        var group=new GroupBox{Text="Thông tin sản phẩm",Dock=DockStyle.Fill}; main.Controls.Add(group,0,0);
        var form=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(8),ColumnCount=4,RowCount=3};
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,18)); form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,32)); form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,18)); form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,32));
        for(int i=0;i<3;i++)form.RowStyles.Add(new RowStyle(SizeType.Percent,33.33f)); group.Controls.Add(form);
        Field(form,"Mã sản phẩm:",id,0,0); Field(form,"Tên sản phẩm:",nameBox,2,0);
        Field(form,"Loại:",category,0,1); Field(form,"Đơn giá:",price,2,1); Field(form,"Số lượng:",quantity,0,2);
        id.ReadOnly=true; category.DropDownStyle=ComboBoxStyle.DropDownList; category.Items.AddRange(new object[]{"Văn phòng phẩm","Đồ uống","Thực phẩm","Gia dụng","Khác"});
        price.Maximum=1000000000; price.ThousandsSeparator=true; quantity.Maximum=100000;
        var buttons=new FlowLayoutPanel{Dock=DockStyle.Fill}; foreach(var b in new[]{add,update,delete,clear}){b.Width=110;b.Height=32;buttons.Controls.Add(b);} main.Controls.Add(buttons,0,1);
        grid.Dock=DockStyle.Fill; grid.AutoGenerateColumns=false; grid.ReadOnly=true; grid.AllowUserToAddRows=false; grid.MultiSelect=false; grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect; grid.RowHeadersVisible=false; grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        grid.Columns.Add(new DataGridViewTextBoxColumn{DataPropertyName=nameof(Product.ProductId),HeaderText="Mã SP"});
        grid.Columns.Add(new DataGridViewTextBoxColumn{DataPropertyName=nameof(Product.ProductName),HeaderText="Tên sản phẩm",FillWeight=150});
        grid.Columns.Add(new DataGridViewTextBoxColumn{DataPropertyName=nameof(Product.Category),HeaderText="Loại"});
        grid.Columns.Add(new DataGridViewTextBoxColumn{DataPropertyName=nameof(Product.Price),HeaderText="Đơn giá",DefaultCellStyle=new DataGridViewCellStyle{Format="N0"}});
        grid.Columns.Add(new DataGridViewTextBoxColumn{DataPropertyName=nameof(Product.Quantity),HeaderText="Số lượng"});
        main.Controls.Add(grid,0,2);
        source.DataSource=ProductRepository.Products; grid.DataSource=source;
        grid.SelectionChanged+=(_,_)=>ShowSelected();
        add.Click+=(_,_)=>AddProduct(); update.Click+=(_,_)=>UpdateProduct(); delete.Click+=(_,_)=>DeleteProduct(); clear.Click+=(_,_)=>ClearForm();
    }
    static void Field(TableLayoutPanel p,string text,Control c,int col,int row){p.Controls.Add(new Label{Text=text,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft},col,row);c.Dock=DockStyle.Fill;p.Controls.Add(c,col+1,row);}
    bool Valid()
    {
        errors.Clear(); bool ok=true;
        if(string.IsNullOrWhiteSpace(nameBox.Text)){errors.SetError(nameBox,"Nhập tên sản phẩm.");ok=false;}
        if(category.SelectedIndex<0){errors.SetError(category,"Chọn loại sản phẩm.");ok=false;}
        if(price.Value<=0){errors.SetError(price,"Đơn giá phải lớn hơn 0.");ok=false;} return ok;
    }
    void AddProduct()
    {
        if(!Valid())return;
        ProductRepository.Products.Add(new Product{ProductId="SP"+(ProductRepository.Products.Count+1).ToString("D3"),ProductName=nameBox.Text.Trim(),Category=category.Text,Price=price.Value,Quantity=(int)quantity.Value});
        ClearForm();
    }
    void UpdateProduct()
    {
        if(source.Current is not Product p || !Valid())return;
        p.ProductName=nameBox.Text.Trim();p.Category=category.Text;p.Price=price.Value;p.Quantity=(int)quantity.Value;source.ResetCurrentItem();ClearForm();
    }
    void DeleteProduct()
    {
        if(source.Current is not Product p)return;
        if(MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?","Xác nhận",MessageBoxButtons.YesNo)==DialogResult.Yes)ProductRepository.Products.Remove(p);
        ClearForm();
    }
    void ShowSelected()
    {
        if(source.Current is not Product p)return;
        id.Text=p.ProductId;nameBox.Text=p.ProductName;category.SelectedItem=p.Category;price.Value=Math.Min(price.Maximum,p.Price);quantity.Value=Math.Min(quantity.Maximum,p.Quantity);
    }
    void ClearForm(){grid.ClearSelection();id.Clear();nameBox.Clear();category.SelectedIndex=-1;price.Value=0;quantity.Value=0;errors.Clear();}
}