using CarApplication.DTOs;
using CarApplication.Entities;

namespace CarApplication.Services;

public interface IBrandService
{
    Task<IEnumerable<BrandResponseDto>> GetAllBrandsAsync();
    Task<BrandResponseDto?> GetBrandByIdAsync(Guid id);
    Task<BrandResponseDto> CreateBrandAsync(CreateOrUpdateBrandDto createBrandDto);
    Task<BrandResponseDto?> UpdateBrandAsync(Guid id, CreateOrUpdateBrandDto updateBrandDto);
    Task<bool> DeleteBrandAsync(Guid id);
    Task<bool> BrandExistsAsync(Guid id);
}
