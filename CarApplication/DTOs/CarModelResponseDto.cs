using CarApplication.Enums;
using DriveType = CarApplication.Enums.DriveType;

namespace CarApplication.DTOs;

public class CarModelResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public TransmissionType TransmissionType { get; set; }
    public DriveType DriveType { get; set; }
    public DateTime Created { get; set; }
    public DateTime Updated { get; set; }
    public Guid BrandId { get; set; }
}
