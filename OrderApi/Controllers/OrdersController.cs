using Microsoft.AspNetCore.Mvc;
using OrderApi.Models;
using OrderApi.Repositories;

namespace OrderApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly OrderRepository _repo;

        public OrdersController(IConfiguration config)
        {
            _repo = new OrderRepository(config);
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody] Order order)
        {
            _repo.AddOrder(order);
            return Ok("Order created");
        }

        [HttpGet("{id}")]
        public IActionResult GetOrder(int id)
        {
            var order = _repo.GetOrderById(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpGet]
        public IActionResult GetAllOrders()
        {
            return Ok(_repo.GetAllOrders());
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            bool isDeleted = _repo.DeleteOrder(id);

            if (!isDeleted)
                return NotFound("Order not found");

            return Ok("Order deleted");
        }
    }
}