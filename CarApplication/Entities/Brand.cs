namespace CarApplication.Entities;

public class Brand : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string CountryOfOrigin { get; set; } = string.Empty;
    
    public List<CarModel> CarModels { get; set; } = new();
}