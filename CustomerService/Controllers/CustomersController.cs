using Microsoft.AspNetCore.Mvc;

namespace CustomerService.Controllers;

[ApiController]
[Route("customers")]
public class CustomersController : ControllerBase
{
    private static List<string> customers = new()
    {
        "Juan",
        "Maria",
        "Pedro"
    };

    [HttpGet]
    public IActionResult GetCustomers()
    {
        return Ok(customers);
    }

    [HttpGet("{id}")]
    public IActionResult GetCustomer(int id)
    {
        if (id < 0 || id >= customers.Count)
            return NotFound();

        return Ok(customers[id]);
    }
}