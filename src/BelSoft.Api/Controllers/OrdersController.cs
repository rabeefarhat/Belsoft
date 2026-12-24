using Belsoft.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Belsoft.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    // Hard-coded until a database replaces it. Static, because a new controller is created for every request.
    private static readonly List<Order> Orders =                    // ①
    [
        new Order(1, "Contoso Retail", 149.90m),
        new Order(2, "Fabrikam Foods", 1250.00m),
        new Order(3, "Northwind Traders", 89.50m)
    ];

    [HttpGet]
    public ActionResult<List<Order>> GetAll()                       // ②
    {
        return Ok(Orders);
    }

    [HttpGet("{id:int}")]                                           // ③
    public ActionResult<Order> GetById(int id)                      // ④
    {
        Order? order = Orders.Find(o => o.Id == id);                // ⑤

        if (order is null)                                          // ⑥
        {
            return NotFound();
        }

        return Ok(order);                                           // ⑦
    }
}