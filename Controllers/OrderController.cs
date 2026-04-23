
using BackendASP.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BackendASP.Data;

namespace BackendASP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly DataBaseContext _context;

        public OrderController(DataBaseContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<OrderDto>>> GetAllGallreys()
        {
            var orders = await _context.Orders.ToListAsync();
            var orderDtos = orders.Select(p => new OrderDto
            {
                Id = p.Id,
                TotalAmount = p.TotalAmount,
                OrderDate = p.OrderDate,
                UserId = p.UserId,
            }).ToList();
            return Ok(orderDtos);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<List<OrderDto>>> GetOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order is null)
            {
                return NotFound("order not found.");
            }
            var orderDto = new OrderDto
            {
                Id = order.Id,
                TotalAmount = order.TotalAmount,
                OrderDate = order.OrderDate,
                UserId = order.UserId,
               
            };
            return Ok(order);
        }
        [HttpPost]
        public async Task<ActionResult<List<OrderDto>>> AddOrder(OrderDto odDto)
        {
            var order = new Order
            {
                TotalAmount = odDto.TotalAmount,
                OrderDate = odDto.OrderDate,
                UserId = odDto.UserId,
            
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            odDto.Id = order.Id;

            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, odDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<List<OrderDto>>> UpdateOrder(int id, OrderDto updateOr)
        {
            if (id != updateOr.Id)
            {
                return BadRequest("Gallery ID mismatch.");
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound("Gallery not found.");
            }

            order.TotalAmount = updateOr.TotalAmount;
            order.OrderDate = updateOr.OrderDate;
            order.UserId = updateOr.UserId;
            await _context.SaveChangesAsync();

            return Ok(await _context.Orders.ToListAsync());
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<List<OrderDto>>> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound("Gallery not found.");
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<OrderDto>>> GetOrdersByUser(int userId)
        {
            var ordersInUsers = await _context.Orders
                                        .Where(p => p.UserId == userId)
                                        .ToListAsync();

            var orderDtos = ordersInUsers.Select(p => new OrderDto
            {
                Id = p.Id,
                TotalAmount = p.TotalAmount,
                OrderDate = p.OrderDate,
                UserId = p.UserId,
               
            }).ToList();

            return Ok(orderDtos);
        }
    }
}
