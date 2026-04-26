using GoodHamburger.API.DTOs;
using GoodHamburger.API.Models;

namespace GoodHamburger.API.Services;

public interface IOrderService
{
    IEnumerable<MenuItem> GetMenu();
    IEnumerable<OrderResponse> GetAllOrders();
    OrderResponse? GetOrderById(Guid id);
    (OrderResponse? order, string? error) CreateOrder(CreateOrderRequest request);
    (OrderResponse? order, string? error) UpdateOrder(Guid id, UpdateOrderRequest request);
    bool DeleteOrder(Guid id);
}
