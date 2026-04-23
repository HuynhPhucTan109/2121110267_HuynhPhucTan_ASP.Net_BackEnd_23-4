using BackendASP.Model;

namespace BackendASP.Service
{
    public interface IProductRepository
    {
        List<ProductDto> GetAll(string? search);
       
    }
}
