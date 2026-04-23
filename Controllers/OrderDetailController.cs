
using BackendASP.DTO;
using BackendASP.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BackendASP.Data;

namespace BackendASP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailController : ControllerBase
    {
        private readonly DataBaseContext _context;

        public OrderDetailController(DataBaseContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<OrderDetailDto>>> GetAllOrderDetails()
        {
            var orderDetails = await _context.OrderDetails.ToListAsync();
            var orderDetailDtos = orderDetails.Select(p => new OrderDetailDto
            {
                Id = p.Id,
                OrderId = p.OrderId,
                ProductId = p.ProductId,
                Price = p.Price,
                Quantity = p.Quantity,
            }).ToList();

            return Ok(orderDetailDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<List<OrderDetailDto>>> GetOrderDetail(int id)
        {
            var orderDetail = await _context.OrderDetails.FindAsync(id);
            if (orderDetail is null)
            {
                return NotFound("orderDetail not found.");
            }

            var orderDetailDto = new OrderDetailDto
            {
                Id = orderDetail.Id,
                OrderId = orderDetail.OrderId,
                ProductId = orderDetail.ProductId,
                Price = orderDetail.Price,
                Quantity = orderDetail.Quantity,
               
            };
            return Ok(orderDetail);
        }

        [HttpPost]
        public async Task<ActionResult<List<OrderDetailDto>>> AddOrderDetail(OrderDetailDto ordDto)
        {
            var orderDetail = new OrderDetail
            {
                OrderId = ordDto.OrderId,
                ProductId = ordDto.ProductId,
                Price = ordDto.Price,
                Quantity = ordDto.Quantity,
               
            };

            _context.OrderDetails.Add(orderDetail);
            await _context.SaveChangesAsync();

            ordDto.Id = orderDetail.Id;

            return CreatedAtAction(nameof(GetOrderDetail), new { id = orderDetail.Id }, ordDto);
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<OrderDetailDto>> UpdateOrderDetail(int id, OrderDetailDto updateOrd)
        {
            if (id != updateOrd.Id)
            {
                return BadRequest("Order Detail ID mismatch.");
            }

            var orderDetail = await _context.OrderDetails.FindAsync(id);
            if (orderDetail == null)
            {
                return NotFound("Order Detail not found.");
            }

            orderDetail.OrderId = updateOrd.OrderId;
            orderDetail.ProductId = updateOrd.ProductId;
            orderDetail.Price = updateOrd.Price;
            orderDetail.Quantity = updateOrd.Quantity;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderDetailExists(id))
                {
                    return NotFound("Order Detail not found.");
                }
                else
                {
                    throw;
                }
            }

            // Trả về thông tin chi tiết đơn hàng đã cập nhật sau khi lưu vào cơ sở dữ liệu
            return Ok(new OrderDetailDto
            {
                Id = orderDetail.Id,
                OrderId = orderDetail.OrderId,
                ProductId = orderDetail.ProductId,
                Price = orderDetail.Price,
                Quantity = orderDetail.Quantity
            });
        }

        private bool OrderDetailExists(int id)
        {
            return _context.OrderDetails.Any(e => e.Id == id);
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<List<OrderDetailDto>>> DeleteOrderDetail(int id)
        {
            var orderDetail = await _context.OrderDetails.FindAsync(id);
            if (orderDetail == null)
            {
                return NotFound("Product not found.");
            }

            _context.OrderDetails.Remove(orderDetail);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("product/{productId}")]
        public async Task<ActionResult<List<OrderDetailDto>>> GetOrderDetailsByProduct(int productId)
        {
            var orderDetailsInProduct = await _context.OrderDetails
                                        .Where(p => p.ProductId == productId)
            .ToListAsync();

            var OrderDetailDtos = orderDetailsInProduct.Select(p => new OrderDetailDto
            {
                Id = p.Id,
                OrderId = p.OrderId,
                ProductId = p.ProductId,
                Price = p.Price,
                Quantity = p.Quantity,
              
            }).ToList();

            return Ok(OrderDetailDtos);
        }

        [HttpGet("order/{orderId}")]
        public async Task<ActionResult<List<OrderDetailDto>>> GetOrderDetailsByOrder(int orderId)
        {
            var orderDetailsInOrder = await _context.OrderDetails
                                        .Where(p => p.OrderId == orderId)
            .ToListAsync();

            var OrderDetailDtos = orderDetailsInOrder.Select(p => new OrderDetailDto
            {
                Id = p.Id,
                OrderId = p.OrderId,
                ProductId = p.ProductId,
                Price = p.Price,
                Quantity = p.Quantity,
            
            }).ToList();

            return Ok(OrderDetailDtos);
        }
    }
}
