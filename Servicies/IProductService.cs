using webApi.models;
using webApi.Models;
namespace webApi.Servicies
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<Result<ProductDto>> GetPagedFilteredSortedAsync(int page, int pageSize, string? sortBy, string? search);
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task AddProductAsync(ProductSaveDto product);
        //Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
        Task UpdateProductAsync(int id, ProductSaveDto product);
    }
}