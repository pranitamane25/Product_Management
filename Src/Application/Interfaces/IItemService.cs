using Product_Management.Application.DTOs;

namespace Product_Management.Application.Interfaces;

public interface IItemService
{
    Task<IEnumerable<ItemDto>> GetAllItemsAsync();

    Task<ItemDto?> GetItemByIdAsync(int id);

    Task<ItemDto> CreateItemAsync(CreateItemDto createItemDto);

    Task<bool> UpdateItemAsync(int id, UpdateItemDto updateItemDto);

    Task<bool> DeleteItemAsync(int id);
}