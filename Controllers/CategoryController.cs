using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BackendASP.Data;
using BackendASP.Model;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
namespace BackendASP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly DataBaseContext _context;

        public CategoryController(DataBaseContext context)
        {
            _context = context;
        }

        // GET: api/Category
        [HttpGet]
        public async Task<ActionResult> GetAllCategories()
        {
            try
            {
                var categories = await _context.Categories.ToListAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to retrieve categories.");
            }
        }

        // GET: api/Category/5
        [HttpGet("{id}")]
        public async Task<ActionResult> GetCategoryById(int id)
        {
            try
            {
                var category = await _context.Categories.FindAsync(id);
                if (category == null)
                {
                    return NotFound("Category not found.");
                }
                return Ok(category);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to retrieve category.");
            }
        }

        // POST: api/Category
        [HttpPost]
        public IActionResult CreateNew(Category category)
        {
            try
            {
                if (category == null || string.IsNullOrEmpty(category.Name))
                {
                    return BadRequest("Dữ liệu danh mục không hợp lệ.");
                }

                var newCategory = new Category
                {
                    Name = category.Name
                };

                _context.Categories.Add(newCategory);
                _context.SaveChanges();

                return CreatedAtAction(nameof(GetCategoryById), new { id = newCategory.Id }, new { Id = newCategory.Id, Name = newCategory.Name });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError, "Đã xảy ra lỗi khi thêm danh mục.");
            }
        }



        // PUT: api/Category/5
        [HttpPut("{id}")]
        public async Task<ActionResult<CategoryDto>> UpdateCategory(int id, CategoryDto categoryDto)
        {
            if (id != categoryDto.Id)
            {
                return BadRequest("Category ID mismatch.");
            }

            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound("Category not found.");
            }

            category.Name = categoryDto.Name;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoryExists(id))
                {
                    return NotFound("Category not found.");
                }
                else
                {
                    throw;
                }
            }

            // Chú ý: Trả về đối tượng CategoryDto đã được cập nhật
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }

     

        // DELETE: api/Category/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCategory(int id)
        {
            try
            {
                var category = await _context.Categories.FindAsync(id);
                if (category == null)
                {
                    return NotFound("Category not found.");
                }

                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to delete category.");
            }
        }

        private bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.Id == id);
        }
    }
}
