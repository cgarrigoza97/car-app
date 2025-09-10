namespace CarApplication.DTOs;

public class BrandResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CountryOfOrigin { get; set; } = string.Empty;
    public DateTime Created { get; set; }
    public DateTime Updated { get; set; }
}
