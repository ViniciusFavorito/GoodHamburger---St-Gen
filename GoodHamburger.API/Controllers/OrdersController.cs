using GoodHamburger.API.DTOs;
using GoodHamburger.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GoodHamburger.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll() => Ok(orderService.GetAllOrders());

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var order = orderService.GetOrderById(id);
        return order is null ? NotFound(new { message = $"Pedido {id} não encontrado." }) : Ok(order);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateOrderRequest request)
    {
        var (order, error) = orderService.CreateOrder(request);
        if (error is not null) return BadRequest(new { message = error });
        return CreatedAtAction(nameof(GetById), new { id = order!.Id }, order);
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, [FromBody] UpdateOrderRequest request)
    {
        var (order, error) = orderService.UpdateOrder(id, request);
        if (error is not null) return BadRequest(new { message = error });
        return order is null ? NotFound(new { message = $"Pedido {id} não encontrado." }) : Ok(order);
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        var deleted = orderService.DeleteOrder(id);
        return deleted ? NoContent() : NotFound(new { message = $"Pedido {id} não encontrado." });
    }
}
