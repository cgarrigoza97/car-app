using CarApplication.DTOs;
using CarApplication.Entities;
using CarApplication.Extensions;
using CarApplication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarApplication.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BrandController : ControllerBase
{
    private readonly IBrandService _brandService;

    public BrandController(IBrandService brandService)
    {
        _brandService = brandService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BrandResponseDto>>> GetAllBrands()
    {
        var brandDtos = await _brandService.GetAllBrandsAsync();
        return Ok(brandDtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BrandResponseDto>> GetBrand(Guid id)
    {
        var brandDto = await _brandService.GetBrandByIdAsync(id);
        if (brandDto == null)
        {
            return NotFound($"Brand with ID {id} not found.");
        }
        return Ok(brandDto);
    }

    [HttpPost]
    public async Task<ActionResult<BrandResponseDto>> CreateBrand(CreateOrUpdateBrandDto createBrandDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var brandDto = await _brandService.CreateBrandAsync(createBrandDto);
        return CreatedAtAction(nameof(GetBrand), new { id = brandDto.Id }, brandDto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<BrandResponseDto>> UpdateBrand(Guid id, CreateOrUpdateBrandDto updateBrandDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var brandDto = await _brandService.UpdateBrandAsync(id, updateBrandDto);
        if (brandDto == null)
        {
            return NotFound($"Brand with ID {id} not found.");
        }

        return Ok(brandDto);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteBrand(Guid id)
    {
        var deleted = await _brandService.DeleteBrandAsync(id);
        if (!deleted)
        {
            return NotFound($"Brand with ID {id} not found.");
        }

        return NoContent();
    }
}
