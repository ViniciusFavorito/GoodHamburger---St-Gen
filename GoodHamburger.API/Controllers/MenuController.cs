using GoodHamburger.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GoodHamburger.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenuController(IOrderService orderService) : ControllerBase
{
    [HttpGet]
    public IActionResult GetMenu() => Ok(orderService.GetMenu());
}
