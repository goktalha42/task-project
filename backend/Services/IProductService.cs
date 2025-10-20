using ProductApi.DTOs;
using ProductApi.Models;

namespace ProductApi.Services
{
    public interface IProductService
    {
        Task<Product> CreateAsync(ProductDto dto);
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<bool> UpdateAsync(int id, ProductDto dto);
        Task<bool> DeleteAsync(int id);
    }
}