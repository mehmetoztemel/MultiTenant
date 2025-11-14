using MultiTenant.DTOs;
using MultiTenant.DTOs.Companies;

namespace MultiTenant.Services.Interfaces
{
    public interface ICompanyService
    {
        Task<ApiResponse<CompanyDto>> CreateCompanyAsync(CreateCompanyDto dto);
        Task<ApiResponse<List<CompanyDto>>> GetAllCompaniesAsync();
        Task<ApiResponse<CompanyDto>> GetCompanyByIdAsync(Guid id);
        Task<ApiResponse<bool>> DeleteCompanyAsync(Guid id);
        Task<ApiResponse<bool>> AddCompanyUserAsync(AddAppUserCompanyDto dto);
    }



}
