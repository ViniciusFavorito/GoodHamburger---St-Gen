using GoodHamburger.API.Data;
using GoodHamburger.API.DTOs;
using GoodHamburger.API.Models;
using GoodHamburger.API.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace GoodHamburger.API.Services;

public class OrderService(AppDbContext db) : IOrderService
{
    public IEnumerable<MenuItem> GetMenu() =>
        db.MenuItems.AsNoTracking().ToList();

    public IEnumerable<OrderResponse> GetAllOrders() =>
        db.Orders
          .AsNoTracking()
          .Include(o => o.Items).ThenInclude(i => i.MenuItem)
          .ToList()
          .Select(BuildResponse);

    public OrderResponse? GetOrderById(Guid id)
    {
        var order = db.Orders
            .AsNoTracking()
            .Include(o => o.Items).ThenInclude(i => i.MenuItem)
            .FirstOrDefault(o => o.Id == id);

        return order is null ? null : BuildResponse(order);
    }

    public (OrderResponse? order, string? error) CreateOrder(CreateOrderRequest request)
    {
        var (items, error) = ValidateAndResolveItems(request.ItemIds);
        if (error is not null) return (null, error);

        var order = new Order();
        order.Items = items!.Select(m => new OrderItem { MenuItemId = m.Id }).ToList();
        ApplyPricing(order, items!);

        db.Orders.Add(order);
        db.SaveChanges();

        return (GetOrderById(order.Id), null);
    }

    public (OrderResponse? order, string? error) UpdateOrder(Guid id, UpdateOrderRequest request)
    {
        var order = db.Orders.Include(o => o.Items).FirstOrDefault(o => o.Id == id);
        if (order is null) return (null, null);

        var (items, error) = ValidateAndResolveItems(request.ItemIds);
        if (error is not null) return (null, error);

        db.OrderItems.RemoveRange(order.Items);
        order.Items = items!.Select(m => new OrderItem { MenuItemId = m.Id }).ToList();
        order.UpdatedAt = DateTime.UtcNow;
        ApplyPricing(order, items!);

        db.SaveChanges();

        return (GetOrderById(order.Id), null);
    }

    public bool DeleteOrder(Guid id)
    {
        var order = db.Orders.Include(o => o.Items).FirstOrDefault(o => o.Id == id);
        if (order is null) return false;

        db.Orders.Remove(order);
        db.SaveChanges();
        return true;
    }

    private (List<MenuItem>? items, string? error) ValidateAndResolveItems(List<int> itemIds)
    {
        if (itemIds.Count == 0)
            return (null, "O pedido deve conter pelo menos um item.");

        var menuItems = db.MenuItems.AsNoTracking().ToList();

        var sandwiches = itemIds.Count(id => menuItems.Any(m => m.Id == id && m.Type == MenuItemType.Sandwich));
        var fries      = itemIds.Count(id => menuItems.Any(m => m.Id == id && m.Type == MenuItemType.Fries));
        var sodas      = itemIds.Count(id => menuItems.Any(m => m.Id == id && m.Type == MenuItemType.Soda));

        if (sandwiches > 1) return (null, "O pedido pode conter apenas um sanduíche.");
        if (fries > 1)      return (null, "O pedido pode conter apenas uma batata frita.");
        if (sodas > 1)      return (null, "O pedido pode conter apenas um refrigerante.");

        var resolved = new List<MenuItem>();
        foreach (var id in itemIds)
        {
            var item = menuItems.FirstOrDefault(m => m.Id == id);
            if (item is null) return (null, $"Item com id {id} não encontrado no cardápio.");
            resolved.Add(item);
        }

        return (resolved, null);
    }

    private static void ApplyPricing(Order order, List<MenuItem> items)
    {
        bool hasSandwich = items.Any(i => i.Type == MenuItemType.Sandwich);
        bool hasFries    = items.Any(i => i.Type == MenuItemType.Fries);
        bool hasSoda     = items.Any(i => i.Type == MenuItemType.Soda);

        decimal discountPercent = (hasSandwich, hasFries, hasSoda) switch
        {
            (true, true, true)  => 20m,
            (true, false, true) => 15m,
            (true, true, false) => 10m,
            _                   => 0m
        };

        decimal subtotal      = items.Sum(i => i.Price);
        decimal discountAmount = Math.Round(subtotal * discountPercent / 100, 2);

        order.Subtotal        = subtotal;
        order.DiscountPercent = discountPercent;
        order.DiscountAmount  = discountAmount;
        order.Total           = subtotal - discountAmount;
    }

    private static OrderResponse BuildResponse(Order order) => new()
    {
        Id              = order.Id,
        Items           = order.Items.Select(i => new OrderItemResponse
        {
            Id    = i.MenuItem.Id,
            Name  = i.MenuItem.Name,
            Price = i.MenuItem.Price,
            Type  = i.MenuItem.Type.ToString()
        }).ToList(),
        Subtotal        = order.Subtotal,
        DiscountPercent = order.DiscountPercent,
        DiscountAmount  = order.DiscountAmount,
        Total           = order.Total,
        CreatedAt       = order.CreatedAt,
        UpdatedAt       = order.UpdatedAt,
    };
}
