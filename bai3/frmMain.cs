namespace SupermarketMDI;
public class frmMain : Form
{
    ToolStripStatusLabel user = new("Người dùng: Admin"), status = new("Sẵn sàng"), time = new();
    ToolStripProgressBar progress = new() { Visible=false, Width=150, Style=ProgressBarStyle.Marquee };
    System.Windows.Forms.Timer clock = new() { Interval=1000 }, sync = new() { Interval=2000 };
    frmProductCatalog productForm;
    frmAsyncReport reportForm;

    public frmMain()
    {
        Text="Hệ thống quản lý siêu thị"; IsMdiContainer=true;
        WindowState=FormWindowState.Maximized; StartPosition=FormStartPosition.CenterScreen;
        var menu=new MenuStrip();
        var sys=new ToolStripMenuItem("Hệ thống");
        sys.DropDownItems.Add("Đăng xuất",null,(_,_)=>MessageBox.Show("Đã đăng xuất (mô phỏng)."));
        sys.DropDownItems.Add("Thoát",null,(_,_)=>Close());
        var catalog=new ToolStripMenuItem("Danh mục");
        catalog.DropDownItems.Add("Quản lý sản phẩm",null,(_,_)=>OpenCatalog());
        var reports=new ToolStripMenuItem("Báo cáo");
        reports.DropDownItems.Add("Thống kê doanh thu",null,(_,_)=>OpenReport());
        var windows=new ToolStripMenuItem("Cửa sổ");
        windows.DropDownItems.Add("Xếp tầng",null,(_,_)=>LayoutMdi(MdiLayout.Cascade));
        windows.DropDownItems.Add("Ngang",null,(_,_)=>LayoutMdi(MdiLayout.TileHorizontal));
        windows.DropDownItems.Add("Dọc",null,(_,_)=>LayoutMdi(MdiLayout.TileVertical));
        menu.Items.AddRange(new ToolStripItem[]{sys,catalog,reports,windows});
        MainMenuStrip=menu; Controls.Add(menu);

        var strip=new StatusStrip();
        strip.Items.Add(user); strip.Items.Add(new ToolStripStatusLabel{Spring=true});
        strip.Items.Add(status); strip.Items.Add(progress); strip.Items.Add(time); Controls.Add(strip);
        clock.Tick+=(_,_)=>time.Text=DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy"); clock.Start();
        sync.Tick+=async (_,_)=> {
            int qty=await Task.Run(()=>ProductRepository.Products.Sum(x=>x.Quantity));
            if(!IsDisposed) { if(InvokeRequired) Invoke(new Action(()=>status.Text=$"Tổng tồn kho: {qty}")); else status.Text=$"Tổng tồn kho: {qty}"; }
        }; sync.Start();
        FormClosing+=(_,e)=> { if(MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình?","Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.No)e.Cancel=true; };
    }
    void OpenCatalog()
    {
        if(productForm==null || productForm.IsDisposed) { productForm=new frmProductCatalog{MdiParent=this}; productForm.FormClosed+=(_,_)=>productForm=null; productForm.Show(); }
        else productForm.Activate();
    }
    void OpenReport()
    {
        if(reportForm==null || reportForm.IsDisposed) { reportForm=new frmAsyncReport(this){MdiParent=this}; reportForm.FormClosed+=(_,_)=>reportForm=null; reportForm.Show(); }
        else reportForm.Activate();
    }
    public void SetLoading(bool value)
    {
        if(InvokeRequired) { Invoke(new Action(()=>SetLoading(value))); return; }
        progress.Visible=value; status.Text=value?"Đang tải báo cáo...":"Sẵn sàng";
    }
}