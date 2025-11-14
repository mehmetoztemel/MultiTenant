using Microsoft.EntityFrameworkCore;
using MultiTenant.Context;
using MultiTenant.DTOs;
using MultiTenant.DTOs.Products;
using MultiTenant.Entities.CompanyDbEntities;
using MultiTenant.Services.Interfaces;

namespace MultiTenant.Services
{
    public class ProductService(CompanyDbContext _context) : IProductService
    {
        public async Task<ApiResponse<ProductDto>> CreateProductAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return ApiResponse<ProductDto>.SuccessResponse(MapToDto(product), "Product created successfully");
        }

        public async Task<ApiResponse<bool>> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return ApiResponse<bool>.ErrorResponse("Product not found");

            product.IsDeleted = true;
            await _context.SaveChangesAsync();
            return ApiResponse<bool>.SuccessResponse(true, "Product deleted successfully");
        }

        public async Task<ApiResponse<List<ProductDto>>> GetAllProductsAsync()
        {
            var products = await _context.Products.ToListAsync();
            return ApiResponse<List<ProductDto>>.SuccessResponse(products.Select(MapToDto).ToList());
        }

        public async Task<ApiResponse<ProductDto>> GetProductByIdAsync(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
                return ApiResponse<ProductDto>.ErrorResponse("Product not found");

            return ApiResponse<ProductDto>.SuccessResponse(MapToDto(product));
        }

        private ProductDto MapToDto(Product product)
        {
            return new ProductDto(product.Id, product.Name, product.Description, product.Price);

        }
    }
}
