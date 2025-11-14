namespace MultiTenant.DTOs.Products
{
    public record ProductDto(int Id, string Name, string Description, decimal Price);
    public record CreateProductDto(string Name, string Description, decimal Price);
}
