namespace GoodHamburger.Web.Models;

public class OrderDto
{
    public Guid Id { get; set; }
    public List<OrderItemDto> Items { get; set; } = [];
    public decimal Subtotal { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class OrderItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Type { get; set; } = string.Empty;
}

public class CreateOrderRequest
{
    public List<int> ItemIds { get; set; } = [];
}
