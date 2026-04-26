using GoodHamburger.Web.Models;
using System.Net.Http.Json;

namespace GoodHamburger.Web.Services;

public class ApiService(HttpClient http)
{
    public Task<List<MenuItemDto>?> GetMenuAsync() =>
        http.GetFromJsonAsync<List<MenuItemDto>>("api/menu");

    public Task<List<OrderDto>?> GetOrdersAsync() =>
        http.GetFromJsonAsync<List<OrderDto>>("api/orders");

    public Task<HttpResponseMessage> CreateOrderAsync(CreateOrderRequest request) =>
        http.PostAsJsonAsync("api/orders", request);

    public Task<HttpResponseMessage> DeleteOrderAsync(Guid id) =>
        http.DeleteAsync($"api/orders/{id}");
}
