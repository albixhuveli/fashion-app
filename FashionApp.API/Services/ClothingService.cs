using FashionApp.API.Data;
using FashionApp.API.Models;

namespace FashionApp.API.Services;

public class ClothingService : IClothingService
{
    private readonly FashionDbContext _context;

    public ClothingService(FashionDbContext context)
    {
        _context = context;
    }

    public ClothingItem? GetById(int id)
    {
        return _context.ClothingItems.Find(id);
    }

    public List<ClothingItem> GetAll()
    {
        return _context.ClothingItems.ToList();
    }

    public List<ClothingItem> GetByCategory(string category)
    {
        return _context.ClothingItems
            .Where(item => item.Category == category)
            .ToList();    
    }
    public ClothingItem AddClothing(ClothingItem clothingItem)
    {
        _context.ClothingItems.Add(clothingItem);
        _context.SaveChanges();
        return clothingItem;
    }

    public ClothingItem? UpdateClothing(int id, ClothingItem updatedItem)
    {
        var clothingItem = _context.ClothingItems.Find(id);
        if (clothingItem == null)
        {
            return null;
        }
        clothingItem.Name = updatedItem.Name;
        clothingItem.Category = updatedItem.Category;
        clothingItem.Color = updatedItem.Color;
        clothingItem.ImageUrl = updatedItem.ImageUrl;

        _context.SaveChanges();
        return clothingItem;
    }

    public bool DeleteClothing(int id)
    {
        var clothingItem = _context.ClothingItems.Find(id);
        if (clothingItem == null)
        {
            return false;
        }
        _context.ClothingItems.Remove(clothingItem);
        _context.SaveChanges();
        return true;
    }
}