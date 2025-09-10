using CarApplication.Data;
using CarApplication.DTOs;
using CarApplication.Entities;
using CarApplication.Services;
using Microsoft.EntityFrameworkCore;

namespace Test.Services;

[TestFixture]
public class BrandServiceTests
{
    private ApplicationDbContext _context;
    private BrandService _brandService;

    [SetUp]
    public void Setup()
    {
        _context = TestDbContextFactory.CreateInMemoryDbContext();
        _brandService = new BrandService(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    [Test]
    public async Task GetAllBrandsAsync_ReturnsOnlyActiveBrands()
    {
        var activeBrand = new Brand { Id = Guid.NewGuid(), Name = "Toyota", CountryOfOrigin = "Japan", IsDeleted = false };
        var deletedBrand = new Brand { Id = Guid.NewGuid(), Name = "Nissan", CountryOfOrigin = "Japan", IsDeleted = true };

        _context.Brands.AddRange(activeBrand, deletedBrand);
        await _context.SaveChangesAsync();

        var result = await _brandService.GetAllBrandsAsync();

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count(), Is.EqualTo(1));
        Assert.That(result.First().Name, Is.EqualTo("Toyota"));
    }

    [Test]
    public async Task GetBrandByIdAsync_ReturnsNull_WhenBrandDoesNotExist()
    {
        var nonExistentId = Guid.NewGuid();

        var result = await _brandService.GetBrandByIdAsync(nonExistentId);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetBrandByIdAsync_ReturnsBrand_WhenBrandExists()
    {
        var brand = new Brand { Id = Guid.NewGuid(), Name = "Mercedes Benz", CountryOfOrigin = "Germany", IsDeleted = false };
        _context.Brands.Add(brand);
        await _context.SaveChangesAsync();

        var result = await _brandService.GetBrandByIdAsync(brand.Id);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(brand.Id));
        Assert.That(result.Name, Is.EqualTo("Mercedes Benz"));
        Assert.That(result.CountryOfOrigin, Is.EqualTo("Germany"));
    }

    [Test]
    public async Task CreateBrandAsync_CreatesNewBrand()
    {
        var createBrandDto = new CreateOrUpdateBrandDto { Name = "BMW", CountryOfOrigin = "Germany" };

        var result = await _brandService.CreateBrandAsync(createBrandDto);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.Not.EqualTo(Guid.Empty));
        Assert.That(result.Name, Is.EqualTo("BMW"));
        Assert.That(result.CountryOfOrigin, Is.EqualTo("Germany"));
    }

    [Test]
    public async Task UpdateBrandAsync_ReturnsNull_WhenBrandDoesNotExist()
    {
        var nonExistentId = Guid.NewGuid();
        var updateBrandDto = new CreateOrUpdateBrandDto { Name = "Ford", CountryOfOrigin = "USA" };

        var result = await _brandService.UpdateBrandAsync(nonExistentId, updateBrandDto);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task UpdateBrandAsync_UpdatesBrand_WhenBrandExists()
    {
        var originalBrand = new Brand { Id = Guid.NewGuid(), Name = "Hyund", CountryOfOrigin = "Korea", IsDeleted = false };
        _context.Brands.Add(originalBrand);
        await _context.SaveChangesAsync();

        var updateBrandDto = new CreateOrUpdateBrandDto { Name = "Hyundai", CountryOfOrigin = "South Korea" };

        var result = await _brandService.UpdateBrandAsync(originalBrand.Id, updateBrandDto);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(originalBrand.Id));
        Assert.That(result.Name, Is.EqualTo("Hyundai"));
        Assert.That(result.CountryOfOrigin, Is.EqualTo("South Korea"));
    }

    [Test]
    public async Task UpdateBrandAsync_ReturnsNull_WhenBrandIsDeleted()
    {
        var deletedBrand = new Brand { Id = Guid.NewGuid(), Name = "Ferrari", CountryOfOrigin = "Italy", IsDeleted = true };
        _context.Brands.Add(deletedBrand);
        await _context.SaveChangesAsync();

        var updateBrandDto = new CreateOrUpdateBrandDto { Name = "New Ferrari", CountryOfOrigin = "Italy" };

        var result = await _brandService.UpdateBrandAsync(deletedBrand.Id, updateBrandDto);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task DeleteBrandAsync_SoftDeletesBrand_WhenBrandExists()
    {
        var brand = new Brand { Id = Guid.NewGuid(), Name = "Lamgorghini", CountryOfOrigin = "Italy", IsDeleted = false };
        _context.Brands.Add(brand);
        await _context.SaveChangesAsync();

        var result = await _brandService.DeleteBrandAsync(brand.Id);

        Assert.That(result, Is.True);
        
        var deletedBrand = await _context.Brands.IgnoreQueryFilters().FirstOrDefaultAsync(b => b.Id == brand.Id);
        Assert.That(deletedBrand, Is.Not.Null);
        Assert.That(deletedBrand.IsDeleted, Is.True);
    }

    [Test]
    public async Task BrandExistsAsync_ReturnsFalse_WhenBrandDoesNotExist()
    {
        var nonExistentId = Guid.NewGuid();

        var result = await _brandService.BrandExistsAsync(nonExistentId);

        Assert.That(result, Is.False);
    }

    [Test]
    public async Task BrandExistsAsync_ReturnsTrue_WhenBrandExists()
    {
        var brand = new Brand { Id = Guid.NewGuid(), Name = "Fiat", CountryOfOrigin = "Italy", IsDeleted = false };
        _context.Brands.Add(brand);
        await _context.SaveChangesAsync();

        var result = await _brandService.BrandExistsAsync(brand.Id);

        Assert.That(result, Is.True);
    }

    [Test]
    public async Task BrandExistsAsync_ReturnsFalse_WhenBrandIsDeleted()
    {
        var deletedBrand = new Brand { Id = Guid.NewGuid(), Name = "Chevrolet", CountryOfOrigin = "USA", IsDeleted = true };
        _context.Brands.Add(deletedBrand);
        await _context.SaveChangesAsync();

        var result = await _brandService.BrandExistsAsync(deletedBrand.Id);

        Assert.That(result, Is.False);
    }
}
