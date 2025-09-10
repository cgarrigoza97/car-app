using CarApplication.Data;
using CarApplication.DTOs;
using CarApplication.Entities;
using CarApplication.Extensions;
using Microsoft.EntityFrameworkCore;

namespace CarApplication.Services;

public class CarModelService : ICarModelService
{
    private readonly ApplicationDbContext _context;
    private readonly IBrandService _brandService;

    public CarModelService(ApplicationDbContext context, IBrandService brandService)
    {
        _context = context;
        _brandService = brandService;
    }

    public async Task<IEnumerable<CarModelResponseDto>> GetAllCarModelsAsync()
    {
        var carModels = await _context.CarModels
            .Include(cm => cm.Brand)
            .ToListAsync();
        return carModels.ToResponseDto();
    }

    public async Task<CarModelResponseDto?> GetCarModelByIdAsync(Guid id)
    {
        var carModel = await _context.CarModels
            .Include(cm => cm.Brand)
            .FirstOrDefaultAsync(cm => cm.Id == id);
        return carModel?.ToResponseDto();
    }

    public async Task<IEnumerable<CarModelResponseDto>> GetCarModelsByBrandIdAsync(Guid brandId)
    {
        var carModels = await _context.CarModels
            .Include(cm => cm.Brand)
            .Where(cm => cm.BrandId == brandId)
            .ToListAsync();
        return carModels.ToResponseDto();
    }

    public async Task<CarModelResponseDto> CreateCarModelAsync(CreateOrUpdateCarModelDto createCarModelDto)
    {
        var brandExists = await _brandService.BrandExistsAsync(createCarModelDto.BrandId);
        if (!brandExists)
        {
            throw new ArgumentException("Brand does not exist");
        }

        var cardModelNameExists = await CarModelExistsAsync(createCarModelDto.Name);
        if (cardModelNameExists)
        {
            throw new ArgumentException("Card Model already exists");
        }

        var carModel = new CarModel
        {
            Id = Guid.NewGuid(),
            Name = createCarModelDto.Name,
            Year = createCarModelDto.Year,
            BrandId = createCarModelDto.BrandId,
            TransmissionType = createCarModelDto.TransmissionType,
            DriveType = createCarModelDto.DriveType,
            Created = DateTime.UtcNow,
            Update = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.CarModels.Add(carModel);
        await _context.SaveChangesAsync();
            
        return carModel.ToResponseDto();
    }

    public async Task<CarModelResponseDto?> UpdateCarModelAsync(Guid id, CreateOrUpdateCarModelDto updateCarModelDto)
    {
        var existingCarModel = await _context.CarModels.FirstOrDefaultAsync(cm => cm.Id == id);
        if (existingCarModel == null)
        {
            return null;
        }

        if (existingCarModel.BrandId != updateCarModelDto.BrandId)
        {
            var brandExists = await _brandService.BrandExistsAsync(updateCarModelDto.BrandId);
            if (!brandExists)
            {
                throw new ArgumentException("Brand does not exist", nameof(updateCarModelDto.BrandId));
            }
        }

        existingCarModel.Name = updateCarModelDto.Name;
        existingCarModel.Year = updateCarModelDto.Year;
        existingCarModel.TransmissionType = updateCarModelDto.TransmissionType;
        existingCarModel.DriveType = updateCarModelDto.DriveType;
        existingCarModel.BrandId = updateCarModelDto.BrandId;
        existingCarModel.Update = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        
        return existingCarModel.ToResponseDto();
    }

    public async Task<bool> DeleteCarModelAsync(Guid id)
    {
        var carModel = await _context.CarModels.FirstOrDefaultAsync(cm => cm.Id == id);
        if (carModel == null)
        {
            return false;
        }

        carModel.IsDeleted = true;
        carModel.Update = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    private async Task<bool> CarModelExistsAsync(string name)
    {
        return await _context.CarModels.AnyAsync(cm => cm.Name == name);
    }
}
