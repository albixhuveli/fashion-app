using FashionApp.API.Models;

namespace FashionApp.API.Services;

public interface IClothingService
{
    ClothingItem? GetById(int id);
    List<ClothingItem> GetAll();
    ClothingItem AddClothing(ClothingItem clothingItem);
    ClothingItem? UpdateClothing(int id, ClothingItem updatedItem);
    List<ClothingItem> GetByCategory(string category);
    bool DeleteClothing(int id);
}