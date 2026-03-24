using Microsoft.AspNetCore.Mvc;

namespace ProductService.Controllers;

[ApiController]
[Route("products")]
public class ProductsController : ControllerBase
{
    private static readonly List<string> products = new()
    {
        "Laptop",
        "Mouse",
        "Keyboard"
    };

    [HttpGet]
    public IActionResult GetProducts()
    {
        return Ok(products);
    }

    [HttpGet("{id}")]
    public IActionResult GetProduct(int id)
    {
        if (id < 0 || id >= products.Count)
            return NotFound();

        return Ok(products[id]);
    }
}