using CarApplication.Data;
using CarApplication.DTOs;
using CarApplication.Entities;
using CarApplication.Extensions;
using Microsoft.EntityFrameworkCore;

namespace CarApplication.Services;

public class BrandService : IBrandService
{
    private readonly ApplicationDbContext _context;

    public BrandService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BrandResponseDto>> GetAllBrandsAsync()
    {
        var brands = await _context.Brands
            .Include(b => b.CarModels)
            .ToListAsync();
        return brands.ToResponseDto();
    }

    public async Task<BrandResponseDto?> GetBrandByIdAsync(Guid id)
    {
        var brand = await _context.Brands
            .Include(b => b.CarModels)
            .FirstOrDefaultAsync(b => b.Id == id);
        return brand?.ToResponseDto();
    }

    public async Task<BrandResponseDto> CreateBrandAsync(CreateOrUpdateBrandDto createBrandDto)
    {
        var brand = new Brand
        {
            Id = Guid.NewGuid(),
            Name = createBrandDto.Name,
            CountryOfOrigin = createBrandDto.CountryOfOrigin,
            Created = DateTime.UtcNow,
            Update = DateTime.UtcNow,
            IsDeleted = false,
            CarModels = new List<CarModel>()
        };

        _context.Brands.Add(brand);
        await _context.SaveChangesAsync();
        return brand.ToResponseDto();
    }

    public async Task<BrandResponseDto?> UpdateBrandAsync(Guid id, CreateOrUpdateBrandDto updateBrandDto)
    {
        var existingBrand = await _context.Brands.FirstOrDefaultAsync(b => b.Id == id);
        if (existingBrand == null)
        {
            return null;
        }

        existingBrand.Name = updateBrandDto.Name;
        existingBrand.CountryOfOrigin = updateBrandDto.CountryOfOrigin;
        existingBrand.Update = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existingBrand.ToResponseDto();
    }

    public async Task<bool> DeleteBrandAsync(Guid id)
    {
        var brand = await _context.Brands.FirstOrDefaultAsync(b => b.Id == id);
        if (brand == null)
        {
            return false;
        }

        brand.IsDeleted = true;
        brand.Update = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> BrandExistsAsync(Guid id)
    {
        return await _context.Brands.AnyAsync(b => b.Id == id);
    }
}
