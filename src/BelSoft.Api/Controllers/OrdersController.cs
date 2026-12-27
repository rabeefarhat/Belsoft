using Belsoft.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Belsoft.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    // Hard-coded until a database replaces it. Static, because a new controller is created for every request.
    private static readonly List<Order> Orders =
    [
        new Order(1, "Contoso Retail", 149.90m),
        new Order(2, "Fabrikam Foods", 1250.00m),
        new Order(3, "Northwind Traders", 89.50m)
    ];

    // Counts upwards and never goes back, so the id of a deleted order is not given to a new one.
    private static int nextId = 4;                                              // ①

    [HttpGet]
    public ActionResult<List<Order>> GetAll()
    {
        return Ok(Orders);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Order> GetById(int id)
    {
        Order? order = Orders.Find(o => o.Id == id);

        if (order is null)
        {
            return NotFound();
        }

        return Ok(order);
    }

    [HttpPost]                                                                  // ②
    public ActionResult<Order> Create(Order order)                              // ③
    {
        // The server chooses the id. An id in the body is ignored.
        Order created = new Order(nextId, order.CustomerName, order.Total);     // ④
        nextId++;

        Orders.Add(created);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);  // ⑤
    }

    [HttpPut("{id:int}")]
    public ActionResult Update(int id, Order order)                             // ⑥
    {
        int index = Orders.FindIndex(o => o.Id == id);                          // ⑦

        if (index == -1)
        {
            return NotFound();
        }

        // The URL says which order this is. An id in the body is ignored.
        Orders[index] = new Order(id, order.CustomerName, order.Total);         // ⑧

        return NoContent();                                                     // ⑨
    }

    [HttpDelete("{id:int}")]
    public ActionResult Delete(int id)
    {
        int removed = Orders.RemoveAll(o => o.Id == id);                        // ⑩

        if (removed == 0)
        {
            return NotFound();
        }

        return NoContent();
    }
}