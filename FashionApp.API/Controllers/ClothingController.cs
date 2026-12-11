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
    public ActionResult<ClothingItem> GetById(int id)
    {
        var clothingItem = _clothingService.GetById(id);

        if (clothingItem == null)
        {
            return NotFound();
        }

        return Ok(clothingItem);
    }

    [HttpGet]
    public ActionResult<List<ClothingItem>> GetAll()
    {
        return Ok(_clothingService.GetAll());
    }

    [HttpPost]
    public ActionResult<ClothingItem> AddClothing(CreateClothingDto dto)
    {
        var clothingItem = new ClothingItem
        {
            Name = dto.Name,
            Category = dto.Category,
            Color = dto.Color,
            ImageUrl = dto.ImageUrl
        };

        _clothingService.AddClothing(clothingItem);

        return Ok(clothingItem);
    }

    [HttpPut("{id}")]
    public ActionResult<ClothingItem> UpdateClothing(int id, ClothingItem updatedItem)
    {
        var clothingItem = _clothingService.UpdateClothing(id, updatedItem);
        if (clothingItem == null)
        {
            return NotFound();
        }
        return Ok(clothingItem);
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