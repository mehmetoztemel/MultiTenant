using MultiTenant.DTOs;
using MultiTenant.DTOs.Products;

namespace MultiTenant.Services.Interfaces
{
    public interface IProductService
    {
        Task<ApiResponse<List<ProductDto>>> GetAllProductsAsync();
        Task<ApiResponse<ProductDto>> GetProductByIdAsync(int id);
        Task<ApiResponse<ProductDto>> CreateProductAsync(CreateProductDto dto);
        Task<ApiResponse<bool>> DeleteProductAsync(int id);
    }
}
