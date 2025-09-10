using CarApplication.Enums;
using DriveType = CarApplication.Enums.DriveType;

namespace CarApplication.Entities;

public class CarModel : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public TransmissionType TransmissionType { get; set; }
    public DriveType DriveType { get; set; }
    
    public Brand Brand { get; set; } = null!;
    public Guid BrandId { get; set; }
}