using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiTenant.Context;
using MultiTenant.DTOs;
using MultiTenant.Entities.CompanyDbEntities;
using MultiTenant.Services;

namespace MultiTenant.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly CompanyDbContext _context;
    private readonly ITenantService _tenantService;

    public ProductsController(
        CompanyDbContext context,
        ITenantService tenantService)
    {
        _context = context;
        _tenantService = tenantService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<Product>>>> GetAll()
    {
        var tenant = _tenantService.GetCurrentTenant();
        if (tenant == null)
            return BadRequest(ApiResponse<List<Product>>.ErrorResponse(
                "No tenant selected. Please provide X-Company-Id header"));

        var products = await _context.Products
            .ToListAsync();

        return Ok(ApiResponse<List<Product>>.SuccessResponse(products));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<Product>>> GetById(int id)
    {
        var tenant = _tenantService.GetCurrentTenant();
        if (tenant == null)
            return BadRequest(ApiResponse<Product>.ErrorResponse("No tenant selected"));

        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound(ApiResponse<Product>.ErrorResponse("Product not found"));

        return Ok(ApiResponse<Product>.SuccessResponse(product));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<Product>>> Create(Product product)
    {
        var tenant = _tenantService.GetCurrentTenant();
        if (tenant == null)
            return BadRequest(ApiResponse<Product>.ErrorResponse("No tenant selected"));

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<Product>.SuccessResponse(
            product,
            "Product created successfully"));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<Product>>> Update(int id, Product product)
    {
        var tenant = _tenantService.GetCurrentTenant();
        if (tenant == null)
            return BadRequest(ApiResponse<Product>.ErrorResponse("No tenant selected"));

        if (id != product.Id)
            return BadRequest(ApiResponse<Product>.ErrorResponse("ID mismatch"));

        var existing = await _context.Products.FindAsync(id);
        if (existing == null)
            return NotFound(ApiResponse<Product>.ErrorResponse("Product not found"));

        existing.Name = product.Name;
        existing.Description = product.Description;
        existing.Price = product.Price;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(ApiResponse<Product>.SuccessResponse(
            existing,
            "Product updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id)
    {
        var tenant = _tenantService.GetCurrentTenant();
        if (tenant == null)
            return BadRequest(ApiResponse<bool>.ErrorResponse("No tenant selected"));

        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return NotFound(ApiResponse<bool>.ErrorResponse("Product not found"));

        product.IsDeleted = true;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(ApiResponse<bool>.SuccessResponse(true, "Product deleted successfully"));
    }
}