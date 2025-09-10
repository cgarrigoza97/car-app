using CarApplication.DTOs;
using CarApplication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarApplication.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CarModelController : ControllerBase
{
    private readonly ICarModelService _carModelService;

    public CarModelController(ICarModelService carModelService)
    {
        _carModelService = carModelService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CarModelResponseDto>>> GetAllCarModels()
    {
        var carModelDtos = await _carModelService.GetAllCarModelsAsync();
        return Ok(carModelDtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CarModelResponseDto>> GetCarModel(Guid id)
    {
        var carModelDto = await _carModelService.GetCarModelByIdAsync(id);
        if (carModelDto == null)
        {
            return NotFound($"Car model with ID {id} not found.");
        }
        return Ok(carModelDto);
    }

    [HttpGet("brand/{brandId}")]
    public async Task<ActionResult<IEnumerable<CarModelResponseDto>>> GetCarModelsByBrand(Guid brandId)
    {
        var carModelDtos = await _carModelService.GetCarModelsByBrandIdAsync(brandId);
        return Ok(carModelDtos);
    }

    [HttpPost]
    public async Task<ActionResult<CarModelResponseDto>> CreateCarModel(CreateOrUpdateCarModelDto createCarModelDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var carModelDto = await _carModelService.CreateCarModelAsync(createCarModelDto);
            return CreatedAtAction(nameof(GetCarModel), new { id = carModelDto.Id }, carModelDto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CarModelResponseDto>> UpdateCarModel(Guid id, CreateOrUpdateCarModelDto updateCarModelDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var carModelDto = await _carModelService.UpdateCarModelAsync(id, updateCarModelDto);
            if (carModelDto == null)
            {
                return NotFound($"Car model with ID {id} not found.");
            }

            return Ok(carModelDto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCarModel(Guid id)
    {
        var deleted = await _carModelService.DeleteCarModelAsync(id);
        if (!deleted)
        {
            return NotFound($"Car model with ID {id} not found.");
        }

        return NoContent();
    }
}
