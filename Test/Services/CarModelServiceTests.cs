using CarApplication.Data;
using CarApplication.DTOs;
using CarApplication.Entities;
using CarApplication.Enums;
using CarApplication.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using DriveType = CarApplication.Enums.DriveType;

namespace Test.Services;

[TestFixture]
public class CarModelServiceTests
{
    private ApplicationDbContext _context;
    private Mock<IBrandService> _mockBrandService;
    private CarModelService _carModelService;

    [SetUp]
    public void Setup()
    {
        _context = TestDbContextFactory.CreateInMemoryDbContext();
        _mockBrandService = new Mock<IBrandService>();
        _carModelService = new CarModelService(_context, _mockBrandService.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    private Brand CreateTestBrand()
    {
        return new Brand
        {
            Id = Guid.NewGuid(),
            Name = "Toyota",
            CountryOfOrigin = "Japan",
            IsDeleted = false,
            Created = DateTime.UtcNow,
            Update = DateTime.UtcNow
        };
    }

    private CarModel CreateTestCarModel(Brand brand)
    {
        return new CarModel
        {
            Id = Guid.NewGuid(),
            Name = "Corolla",
            Year = 2025,
            TransmissionType = TransmissionType.Automatic,
            DriveType = DriveType.FrontWheelDrive,
            BrandId = brand.Id,
            Brand = brand,
            IsDeleted = false,
            Created = DateTime.UtcNow,
            Update = DateTime.UtcNow
        };
    }

    [Test]
    public async Task GetAllCarModelsAsync_ReturnsOnlyActiveCarModels()
    {
        var brand = CreateTestBrand();
        _context.Brands.Add(brand);

        var activeCarModel = CreateTestCarModel(brand);
        var deletedCarModel = new CarModel
        {
            Id = Guid.NewGuid(),
            Name = "Hilux",
            Year = 2020,
            TransmissionType = TransmissionType.Manual,
            DriveType = DriveType.RearWheelDrive,
            BrandId = brand.Id,
            Brand = brand,
            IsDeleted = true,
            Created = DateTime.UtcNow,
            Update = DateTime.UtcNow
        };

        _context.CarModels.AddRange(activeCarModel, deletedCarModel);
        await _context.SaveChangesAsync();

        var result = await _carModelService.GetAllCarModelsAsync();

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count(), Is.EqualTo(1));
        Assert.That(result.First().Name, Is.EqualTo("Corolla"));
        Assert.That(result.First().BrandId, Is.EqualTo(brand.Id)); 
    }

    [Test]
    public async Task GetCarModelByIdAsync_ReturnsCarModel()
    {
        var brand = CreateTestBrand();
        _context.Brands.Add(brand);

        var carModel = CreateTestCarModel(brand);
        _context.CarModels.Add(carModel);
        await _context.SaveChangesAsync();

        var result = await _carModelService.GetCarModelByIdAsync(carModel.Id);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(carModel.Id));
        Assert.That(result.Name, Is.EqualTo("Corolla"));
        Assert.That(result.BrandId, Is.EqualTo(brand.Id));
    }

    [Test]
    public async Task GetCarModelsByBrandIdAsync_ReturnsCarModelsForBrand_WhenCarModelsExist()
    {
        var brand1 = CreateTestBrand();
        var brand2 = new Brand { Id = Guid.NewGuid(), Name = "Honda", CountryOfOrigin = "Japan", IsDeleted = false };
        _context.Brands.AddRange(brand1, brand2);

        var carModel1 = CreateTestCarModel(brand1);
        var carModel2 = new CarModel
        {
            Id = Guid.NewGuid(),
            Name = "Fortuner",
            Year = 2023,
            TransmissionType = TransmissionType.Manual,
            DriveType = DriveType.FrontWheelDrive,
            BrandId = brand1.Id,
            Brand = brand1,
            IsDeleted = false
        };
        var carModel3 = new CarModel
        {
            Id = Guid.NewGuid(),
            Name = "Civic",
            Year = 2023,
            TransmissionType = TransmissionType.Automatic,
            DriveType = DriveType.FrontWheelDrive,
            BrandId = brand2.Id,
            Brand = brand2,
            IsDeleted = false
        };

        _context.CarModels.AddRange(carModel1, carModel2, carModel3);
        await _context.SaveChangesAsync();

        var result = await _carModelService.GetCarModelsByBrandIdAsync(brand1.Id);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count(), Is.EqualTo(2));
        Assert.That(result.All(cm => cm.BrandId == brand1.Id), Is.True);
        Assert.That(result.Any(cm => cm.Name == "Fortuner"), Is.True);
        Assert.That(result.Any(cm => cm.Name == "Corolla"), Is.True);
    }

    [Test]
    public async Task CreateCarModelAsync_ThrowsArgumentException_WhenBrandDoesNotExist()
    {
        var brandId = Guid.NewGuid();
        var createCarModelDto = new CreateOrUpdateCarModelDto
        {
            Name = "Fiesta",
            Year = 2023,
            TransmissionType = TransmissionType.Automatic,
            DriveType = DriveType.FrontWheelDrive,
            BrandId = brandId
        };

        _mockBrandService.Setup(x => x.BrandExistsAsync(brandId)).ReturnsAsync(false);

        var exception = Assert.ThrowsAsync<ArgumentException>(
            () => _carModelService.CreateCarModelAsync(createCarModelDto));
        
        Assert.That(exception.Message, Does.Contain("Brand does not exist"));
        Assert.That(exception.ParamName, Is.EqualTo("BrandId"));
    }

    [Test]
    public async Task CreateCarModelAsync_CreatesCarModel_WhenBrandExists()
    {
        var brand = CreateTestBrand();
        _context.Brands.Add(brand);
        await _context.SaveChangesAsync();

        var createCarModelDto = new CreateOrUpdateCarModelDto
        {
            Name = "Vitz",
            Year = 2024,
            TransmissionType = TransmissionType.Automatic,
            DriveType = DriveType.AllWheelDrive,
            BrandId = brand.Id
        };

        _mockBrandService.Setup(x => x.BrandExistsAsync(brand.Id)).ReturnsAsync(true);

        var result = await _carModelService.CreateCarModelAsync(createCarModelDto);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Name, Is.EqualTo("Vitz"));
        Assert.That(result.Year, Is.EqualTo(2024));
        Assert.That(result.BrandId, Is.EqualTo(brand.Id));
    }

    [Test]
    public async Task UpdateCarModelAsync_UpdatesCarModel_WhenCarModelExistsAndBrandNotChanged()
    {
        var brand = CreateTestBrand();
        _context.Brands.Add(brand);

        var originalCarModel = CreateTestCarModel(brand);
        _context.CarModels.Add(originalCarModel);
        await _context.SaveChangesAsync();

        var updateCarModelDto = new CreateOrUpdateCarModelDto
        {
            Name = "New Corolla",
            Year = 2024,
            TransmissionType = TransmissionType.Manual,
            DriveType = DriveType.AllWheelDrive,
            BrandId = brand.Id
        };

        var result = await _carModelService.UpdateCarModelAsync(originalCarModel.Id, updateCarModelDto);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(originalCarModel.Id));
        Assert.That(result.Name, Is.EqualTo("New Corolla"));
        Assert.That(result.Year, Is.EqualTo(2024));
        Assert.That(result.TransmissionType, Is.EqualTo(TransmissionType.Manual));
        Assert.That(result.DriveType, Is.EqualTo(DriveType.AllWheelDrive));
        Assert.That(result.BrandId, Is.EqualTo(brand.Id));
    }

    [Test]
    public async Task UpdateCarModelAsync_ThrowsArgumentException_WhenChangingToNonExistentBrand()
    {
        var originalBrand = CreateTestBrand();
        _context.Brands.Add(originalBrand);

        var carModel = CreateTestCarModel(originalBrand);
        _context.CarModels.Add(carModel);
        await _context.SaveChangesAsync();

        var newBrandId = Guid.NewGuid();
        var updateCarModelDto = new CreateOrUpdateCarModelDto
        {
            Name = "New Vitz",
            Year = 2024,
            TransmissionType = TransmissionType.Manual,
            DriveType = DriveType.RearWheelDrive,
            BrandId = newBrandId
        };

        _mockBrandService.Setup(x => x.BrandExistsAsync(newBrandId)).ReturnsAsync(false);

        var exception = Assert.ThrowsAsync<ArgumentException>(
            () => _carModelService.UpdateCarModelAsync(carModel.Id, updateCarModelDto));
        
        Assert.That(exception.Message, Does.Contain("Brand does not exist"));
        Assert.That(exception.ParamName, Is.EqualTo("BrandId"));
    }

    [Test]
    public async Task UpdateCarModelAsync_UpdatesCarModel_WhenChangingToExistingBrand()
    {
        var originalBrand = CreateTestBrand();
        var newBrand = new Brand { Id = Guid.NewGuid(), Name = "Honda", CountryOfOrigin = "Japan", IsDeleted = false };
        _context.Brands.AddRange(originalBrand, newBrand);

        var carModel = CreateTestCarModel(originalBrand);
        _context.CarModels.Add(carModel);
        await _context.SaveChangesAsync();

        var updateCarModelDto = new CreateOrUpdateCarModelDto
        {
            Name = "CRV",
            Year = 2024,
            TransmissionType = TransmissionType.Manual,
            DriveType = DriveType.RearWheelDrive,
            BrandId = newBrand.Id
        };

        _mockBrandService.Setup(x => x.BrandExistsAsync(newBrand.Id)).ReturnsAsync(true);

        var result = await _carModelService.UpdateCarModelAsync(carModel.Id, updateCarModelDto);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.BrandId, Is.EqualTo(newBrand.Id));
    }

    [Test]
    public async Task DeleteCarModelAsync_ReturnsFalse_WhenCarModelDoesNotExist()
    {
        var nonExistentId = Guid.NewGuid();

        var result = await _carModelService.DeleteCarModelAsync(nonExistentId);

        Assert.That(result, Is.False);
    }

    [Test]
    public async Task DeleteCarModelAsync_SoftDeletesCarModel_WhenCarModelExists()
    {
        var brand = CreateTestBrand();
        _context.Brands.Add(brand);

        var carModel = CreateTestCarModel(brand);
        _context.CarModels.Add(carModel);
        await _context.SaveChangesAsync();

        var result = await _carModelService.DeleteCarModelAsync(carModel.Id);

        Assert.That(result, Is.True);
        
        var deletedCarModel = await _context.CarModels.IgnoreQueryFilters().FirstOrDefaultAsync(cm => cm.Id == carModel.Id);
        Assert.That(deletedCarModel, Is.Not.Null);
        Assert.That(deletedCarModel.IsDeleted, Is.True);
    }

    [Test]
    public async Task DeleteCarModelAsync_ReturnsFalse_WhenCarModelAlreadyDeleted()
    {
        var brand = CreateTestBrand();
        _context.Brands.Add(brand);

        var deletedCarModel = new CarModel
        {
            Id = Guid.NewGuid(),
            Name = "RAV4",
            Year = 2020,
            TransmissionType = TransmissionType.Manual,
            DriveType = DriveType.RearWheelDrive,
            BrandId = brand.Id,
            Brand = brand,
            IsDeleted = true,
            Created = DateTime.UtcNow,
            Update = DateTime.UtcNow
        };
        _context.CarModels.Add(deletedCarModel);
        await _context.SaveChangesAsync();

        var result = await _carModelService.DeleteCarModelAsync(deletedCarModel.Id);

        Assert.That(result, Is.False);
    }
}
