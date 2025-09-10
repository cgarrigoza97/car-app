using System.ComponentModel.DataAnnotations;

namespace CarApplication.DTOs;

public class CreateOrUpdateBrandDto
{
    [Required(ErrorMessage = "Brand name is required")]
    [StringLength(100, ErrorMessage = "Brand name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Country of origin is required")]
    [StringLength(100, ErrorMessage = "Country of origin cannot exceed 100 characters")]
    public string CountryOfOrigin { get; set; } = string.Empty;
}
