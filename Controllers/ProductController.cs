using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BackendASP.Data;
using BackendASP.Model;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using BackendASP.Service;

namespace BackendASP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly DataBaseContext _context;
        private readonly IProductRepository _productRepository;

        public ProductController(DataBaseContext context, IProductRepository productRepository)
        {
            _context = context;
            _productRepository = productRepository;
        }

        // GET: api/Product
        // GET: api/Product
        [HttpGet]
        public IActionResult GetAllProducts(string? search)
        {
            try
            {
                var result = _productRepository.GetAll(search);
                return Ok(result);
            }
            catch
            {
                return BadRequest("We can't get product");
            }
        }


        // GET: api/Product/5
        [HttpGet("{id}")]
        public async Task<ActionResult> GetProductById(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                {
                    return NotFound("Product not found.");
                }
                return Ok(product);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to retrieve product.");
            }
        }

        // POST: api/Product
        [HttpPost]
        public async Task<ActionResult<List<ProductDto>>> AddProduct(ProductDto prdDto)
        {
            var product = new Product
            {
                Name = prdDto.Name,
                Price = prdDto.Price,
                Image = prdDto.Image,
                Description = prdDto.Description,
                Created = prdDto.Created,
                Updated = prdDto.Updated,
                CategoryId = prdDto.CategoryId
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            prdDto.Id = product.Id;

            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, prdDto);
        }




        [HttpPut("{id}")]
        public async Task<ActionResult<ProductDto>> UpdateProduct(int id, ProductDto updatePrdDto)
        {
            if (id != updatePrdDto.Id)
            {
                return BadRequest("Product ID mismatch.");
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound("Product not found.");
            }

            // Cập nhật thông tin sản phẩm từ dữ liệu mới
            product.Name = updatePrdDto.Name;
            product.Price = updatePrdDto.Price;
            product.Image = updatePrdDto.Image;
            product.Description = updatePrdDto.Description;
            product.Created = updatePrdDto.Created;
            product.Updated = updatePrdDto.Updated;
            product.CategoryId = updatePrdDto.CategoryId;

            // Lưu thay đổi vào cơ sở dữ liệu
            await _context.SaveChangesAsync();

            // Trả về thông tin sản phẩm đã được cập nhật
            return Ok(new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Image = product.Image,
                Description = product.Description,
                Created = product.Created,
                Updated = product.Updated,
                CategoryId = product.CategoryId
            });
        }



        // DELETE: api/Product/5
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            try
            {
                var product = _context.Products.FirstOrDefault(p => p.Id == id);
                if (product == null)
                {
                    return NotFound("Product not found.");
                }

                _context.Products.Remove(product);
                _context.SaveChanges();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to delete product.");
            }
        }

        // Action để hiển thị chi tiết sản phẩm
      
        [HttpGet("Detail/{id}")]
        public IActionResult Detail(int id)
        {
            var product = _context.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound(); // Trả về 404 nếu không tìm thấy sản phẩm
            }

            var response = new
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Image = product.Image,
                Created = product.Created,
                Updated = product.Updated,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.Name // Lấy tên của category và gán vào trường mới
            };

            return Ok(response);
        }

        // GET: api/Product/category/{categoryId}
        [HttpGet("category/{categoryId}")]
        public IActionResult GetProductsByCategory(int categoryId)
        {
            try
            {
                var products = _context.Products.Include(p => p.Category)
                                    .Where(p => p.CategoryId == categoryId)
                                    .ToList();

                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to retrieve products by category.");
            }
        }

    }
}
