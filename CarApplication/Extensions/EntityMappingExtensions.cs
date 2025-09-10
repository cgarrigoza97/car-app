using CarApplication.DTOs;
using CarApplication.Entities;

namespace CarApplication.Extensions;

public static class EntityMappingExtensions
{
    public static BrandResponseDto ToResponseDto(this Brand brand)
    {
        return new BrandResponseDto
        {
            Id = brand.Id,
            Name = brand.Name,
            CountryOfOrigin = brand.CountryOfOrigin,
            Created = brand.Created,
            Updated = brand.Update
        };
    }

    public static CarModelResponseDto ToResponseDto(this CarModel carModel)
    {
        return new CarModelResponseDto
        {
            Id = carModel.Id,
            Name = carModel.Name,
            Year = carModel.Year,
            TransmissionType = carModel.TransmissionType,
            DriveType = carModel.DriveType,
            Created = carModel.Created,
            Updated = carModel.Update,
            BrandId = carModel.BrandId,
        };
    }

    public static IEnumerable<BrandResponseDto> ToResponseDto(this IEnumerable<Brand> brands)
    {
        return brands.Select(b => b.ToResponseDto());
    }

    public static IEnumerable<CarModelResponseDto> ToResponseDto(this IEnumerable<CarModel> carModels)
    {
        return carModels.Select(cm => cm.ToResponseDto());
    }
}
