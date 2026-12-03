namespace SupermarketMDI;
public class frmAsyncReport : Form
{
    readonly frmMain parent;
    readonly Button load=new(){Text="Tải báo cáo doanh thu",Width=190,Height=36};
    readonly Label info=new(){Dock=DockStyle.Fill,Text="Nhấn nút để tải báo cáo.",Padding=new Padding(10)};
    readonly DataGridView grid=new();
    public frmAsyncReport(frmMain main)
    {
        parent=main;Text="Báo cáo thống kê";Width=720;Height=450;
        var layout=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(10),RowCount=3,ColumnCount=1};
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute,48));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,65));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));Controls.Add(layout);
        var panel=new FlowLayoutPanel{Dock=DockStyle.Fill};panel.Controls.Add(load);layout.Controls.Add(panel,0,0);layout.Controls.Add(info,0,1);
        grid.Dock=DockStyle.Fill;grid.ReadOnly=true;grid.AllowUserToAddRows=false;grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;layout.Controls.Add(grid,0,2);
        load.Click+=async(_,_)=>await LoadReport();
    }
    async Task LoadReport()
    {
        load.Enabled=false;info.Text="Đang tải dữ liệu... Giao diện vẫn có thể thao tác.";parent.SetLoading(true);
        try
        {
            var rows=await Task.Run(async()=>{
                await Task.Delay(4000);
                return ProductRepository.Products.Select(x=>new {x.ProductId,x.ProductName,x.Category,x.Quantity,ThanhTien=x.Price*x.Quantity}).ToList();
            });
            grid.DataSource=rows;
            info.Text=$"Đã tải xong. Tổng giá trị hàng tồn: {rows.Sum(x=>x.ThanhTien):N0} đ";
        }
        catch(Exception ex){MessageBox.Show("Lỗi tải báo cáo: "+ex.Message);}
        finally{parent.SetLoading(false);load.Enabled=true;}
    }
}