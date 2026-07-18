using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Product_Management.Application.DTOs;
using Product_Management.Application.Interfaces;

namespace Product_Management.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ItemController : ControllerBase
{
    private readonly IItemService _itemService;

    public ItemController(IItemService itemService)
    {
        _itemService = itemService;
    }

    // GET: api/Item
    [HttpGet]
    public async Task<IActionResult> GetAllItems()
    {
        var items = await _itemService.GetAllItemsAsync();

        if (!items.Any())
        {
            return NotFound(new
            {
                Success = false,
                Message = "No items found."
            });
        }

        return Ok(new
        {
            Success = true,
            Message = "Items retrieved successfully.",
            Data = items
        });
    }

    // GET: api/Item/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetItemById(int id)
    {
        var item = await _itemService.GetItemByIdAsync(id);

        if (item == null)
        {
            return NotFound(new
            {
                Success = false,
                Message = "Item not found."
            });
        }

        return Ok(new
        {
            Success = true,
            Message = "Item retrieved successfully.",
            Data = item
        });
    }

    // POST: api/Item
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateItem(CreateItemDto createItemDto)
    {
        var item = await _itemService.CreateItemAsync(createItemDto);

        return CreatedAtAction(
            nameof(GetItemById),
            new { id = item.Id },
            new
            {
                Success = true,
                Message = "Item created successfully.",
                Data = item
            });
    }

    // PUT: api/Item/5
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateItem(int id, UpdateItemDto updateItemDto)
    {
        var updated = await _itemService.UpdateItemAsync(id, updateItemDto);

        if (!updated)
        {
            return NotFound(new
            {
                Success = false,
                Message = "Item not found."
            });
        }

        return Ok(new
        {
            Success = true,
            Message = "Item updated successfully."
        });
    }

    // DELETE: api/Item/5
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteItem(int id)
    {
        var deleted = await _itemService.DeleteItemAsync(id);

        if (!deleted)
        {
            return NotFound(new
            {
                Success = false,
                Message = "Item not found."
            });
        }

        return Ok(new
        {
            Success = true,
            Message = "Item deleted successfully."
        });
    }
}