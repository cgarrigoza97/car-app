using CarApplication.Enums;
using System.ComponentModel.DataAnnotations;
using DriveType = CarApplication.Enums.DriveType;

namespace CarApplication.DTOs;

public class CreateOrUpdateCarModelDto
{
    [Required(ErrorMessage = "Car model name is required")]
    [StringLength(100, ErrorMessage = "Car model name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Year is required")]
    [Range(2000, 2025, ErrorMessage = "Year must be between 2000 and 2025")]
    public int Year { get; set; }

    [Required(ErrorMessage = "Brand ID is required")]
    public Guid BrandId { get; set; }

    [Required(ErrorMessage = "Transmission type is required")]
    public TransmissionType TransmissionType { get; set; }

    [Required(ErrorMessage = "Drive type is required")]
    public DriveType DriveType { get; set; }
}
