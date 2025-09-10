using CarApplication.DTOs;
using CarApplication.Entities;

namespace CarApplication.Services;

public interface ICarModelService
{
    Task<IEnumerable<CarModelResponseDto>> GetAllCarModelsAsync();
    Task<CarModelResponseDto?> GetCarModelByIdAsync(Guid id);
    Task<IEnumerable<CarModelResponseDto>> GetCarModelsByBrandIdAsync(Guid brandId);
    Task<CarModelResponseDto> CreateCarModelAsync(CreateOrUpdateCarModelDto createCarModelDto);
    Task<CarModelResponseDto?> UpdateCarModelAsync(Guid id, CreateOrUpdateCarModelDto updateCarModelDto);
    Task<bool> DeleteCarModelAsync(Guid id);
}
