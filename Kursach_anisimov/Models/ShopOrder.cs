namespace EnergyShop.Models;

// Заказ покупателя
public class ShopOrder
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CustomerName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public decimal Total { get; set; }
    public List<OrderItem> Items { get; set; } = [];
}

// Позиция заказа
public class OrderItem
{
    public int Id { get; set; }
    public int ShopOrderId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
