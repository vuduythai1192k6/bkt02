using System.ComponentModel;
namespace SupermarketMDI;
public static class ProductRepository
{
    public static BindingList<Product> Products { get; } = new();
    static ProductRepository()
    {
        Products.Add(new Product { ProductId="SP001", ProductName="Bút bi", Category="Văn phòng phẩm", Price=5000, Quantity=100 });
        Products.Add(new Product { ProductId="SP002", ProductName="Vở học sinh", Category="Văn phòng phẩm", Price=12000, Quantity=60 });
        Products.Add(new Product { ProductId="SP003", ProductName="Nước suối", Category="Đồ uống", Price=7000, Quantity=80 });
    }
}