
using BackendASP.Data;
using BackendASP.Model;

using Microsoft.EntityFrameworkCore;

namespace BackendASP.Service
{
    public class ProductRepository : IProductRepository
    {
        private readonly DataBaseContext _context;
        public ProductRepository(DataBaseContext context) 
        {
            _context=context;
        }
       
        public List<ProductDto> GetAll(string? search)
        {

            var productList = _context.Products.AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                productList = productList.Where(x => x.Name.Contains(search));
            }

            var result = productList.Select(x => new ProductDto
            {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price,
                Description = x.Description,
                Image = x.Image,
                CategoryId = x.CategoryId,
                //CategoryName = x.Category != null ? x.Category.Name : string.Empty

            });
            return result.ToList();
        }
        
    }
}
