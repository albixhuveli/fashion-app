using Microsoft.AspNetCore.Mvc;
using FashionApp.API.Models;
using FashionApp.API.Services;
using FashionApp.API.DTOs;

namespace FashionApp.API.Controllers;

    [ApiController]
    [Route("api/[controller]")]
    public class ClothingController : ControllerBase
    {   
        private readonly IClothingService _clothingService;

        public ClothingController(IClothingService clothingService)
        {
            _clothingService = clothingService;
        }

    [HttpGet("{id}")]
    public ActionResult<ClothingItemDto> GetById(int id)
    {
        var clothingItem = _clothingService.GetById(id);

        if (clothingItem == null)
        {
            return NotFound();
        }

        var dto = new ClothingItemDto
        {
            Id = clothingItem.Id,
            Name = clothingItem.Name,
            Category = clothingItem.Category,
            Color = clothingItem.Color,
            ImageUrl = clothingItem.ImageUrl
        };

        return Ok(dto);
    }

    [HttpGet("category/{category}")]
    public ActionResult<List<ClothingItemDto>> GetByCategory(string category)
    {
        var clothingItems = _clothingService.GetByCategory(category);

        var dtos = clothingItems.Select(item => new ClothingItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Category = item.Category,
            Color = item.Color,
            ImageUrl = item.ImageUrl
        }).ToList();

        return Ok(dtos);
    }

    [HttpGet]
    public ActionResult<List<ClothingItemDto>> GetAll()
    {
        var clothingItems = _clothingService.GetAll();

        var dtos = clothingItems.Select(item => new ClothingItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Category = item.Category,
            Color = item.Color,
            ImageUrl = item.ImageUrl
        }).ToList();

        return Ok(dtos);
    }

    [HttpPost]
    public ActionResult<ClothingItemDto> AddClothing(CreateClothingDto dto)
    {
        var clothingItem = new ClothingItem
        {
            Name = dto.Name,
            Category = dto.Category,
            Color = dto.Color,
            ImageUrl = dto.ImageUrl
        };

        var createdItem = _clothingService.AddClothing(clothingItem);

        var responseDto = new ClothingItemDto
        {
            Id = createdItem.Id,
            Name = createdItem.Name,
            Category = createdItem.Category,
            Color = createdItem.Color,
            ImageUrl = createdItem.ImageUrl
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = responseDto.Id },
            responseDto
        );
    }

    [HttpPut("{id}")]
    public ActionResult<ClothingItemDto> UpdateClothing(
        int id, UpdateClothingDto updatedDto)
    {
        var updatedItem = new ClothingItem
        {
            Name = updatedDto.Name,
            Category = updatedDto.Category,
            Color = updatedDto.Color,
            ImageUrl = updatedDto.ImageUrl
        };

        var clothingItem = _clothingService.UpdateClothing(id, updatedItem);

        if (clothingItem == null)
        {
            return NotFound();
        }

        var dto = new ClothingItemDto
        {
            Id = clothingItem.Id,
            Name = clothingItem.Name,
            Category = clothingItem.Category,
            Color = clothingItem.Color,
            ImageUrl = clothingItem.ImageUrl
        };

        return Ok(dto);
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteClothing(int id)
    {
        var deleted = _clothingService.DeleteClothing(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}