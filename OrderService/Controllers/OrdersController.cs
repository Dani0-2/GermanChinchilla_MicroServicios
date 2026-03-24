using Microsoft.AspNetCore.Mvc;

namespace OrderService.Controllers;

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private static List<string> orders = new()
    {
        "Order1",
        "Order2",
        "Order3"
    };

    [HttpGet]
    public IActionResult GetOrders()
    {
        return Ok(orders);
    }

    [HttpGet("{id}")]
    public IActionResult GetOrder(int id)
    {
        if (id < 0 || id >= orders.Count)
            return NotFound();

        return Ok(orders[id]);
    }
}