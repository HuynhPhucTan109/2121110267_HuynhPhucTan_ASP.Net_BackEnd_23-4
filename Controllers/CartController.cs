using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using BackendASP.Data;
using BackendASP.Model;
using System.Linq;

namespace BackendASP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly DataBaseContext _context;

        public CartController(DataBaseContext context)
        {
            _context = context;
        }

        // GET: api/Cart
        [HttpGet]
        public IActionResult GetCarts()
        {
            var carts = _context.Carts.ToList();
            return Ok(carts);
        }

        // GET: api/Cart/5
        [HttpGet("{id}")]
        public IActionResult GetCartById(int id)
        {
            var cart = _context.Carts.Find(id);
            if (cart == null)
            {
                return NotFound();
            }
            return Ok(cart);
        }

        // POST: api/Cart
        [HttpPost]
        public IActionResult CreateCart(Cart Cart)
        {
            if (Cart == null)
            {
                return BadRequest();
            }

            _context.Carts.Add(Cart);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetCartById), new { id = Cart.Id }, Cart);
        }

        // PUT: api/Cart/5
        [HttpPut("{id}")]
        public IActionResult UpdateCart(int id, Cart cart)
        {
            if (id != cart.Id)
            {
                return BadRequest();
            }

            _context.Entry(cart).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api/Cart/5
        [HttpDelete("{id}")]
        public IActionResult DeleteCart(int id)
        {
            var cart = _context.Carts.Find(id);
            if (cart == null)
            {
                return NotFound();
            }

            _context.Carts.Remove(cart);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
