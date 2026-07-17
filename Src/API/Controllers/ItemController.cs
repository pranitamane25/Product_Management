// using Microsoft.AspNetCore.Mvc;
// using Product_Management.Application.DTOs;
// using Product_Management.Application.Interfaces;

// namespace Product_Management.API.Controllers;

// [ApiController]
// [Route("api/[controller]")]
// public class ItemController : ControllerBase
// {
//     private readonly IItemService _itemService;

//     public ItemController(IItemService itemService)
//     {
//         _itemService = itemService;
//     }

//     // GET: api/Item
//     [HttpGet]
//     public async Task<IActionResult> GetAllItems()
//     {
//         var items = await _itemService.GetAllItemsAsync();
//         return Ok(items);
//     }

//     // GET: api/Item/5
//     [HttpGet("{id}")]
//     public async Task<IActionResult> GetItemById(int id)
//     {
//         var item = await _itemService.GetItemByIdAsync(id);

//         if (item == null)
//         {
//             return NotFound(new
//             {
//                 Message = $"Item with Id {id} not found."
//             });
//         }

//         return Ok(item);
//     }

//     // POST: api/Item
//     [HttpPost]
//     public async Task<IActionResult> CreateItem(CreateItemDto createItemDto)
//     {
//         var item = await _itemService.CreateItemAsync(createItemDto);

//         return CreatedAtAction(
//             nameof(GetItemById),
//             new { id = item.Id },
//             item);
//     }

//     // PUT: api/Item/5
//     [HttpPut("{id}")]
//     public async Task<IActionResult> UpdateItem(int id, UpdateItemDto updateItemDto)
//     {
//         var updated = await _itemService.UpdateItemAsync(id, updateItemDto);

//         if (!updated)
//         {
//             return NotFound(new
//             {
//                 Message = $"Item with Id {id} not found."
//             });
//         }

//         return Ok(new
//         {
//             Message = "Item updated successfully."
//         });
//     }

//     // DELETE: api/Item/5
//     [HttpDelete("{id}")]
//     public async Task<IActionResult> DeleteItem(int id)
//     {
//         var deleted = await _itemService.DeleteItemAsync(id);

//         if (!deleted)
//         {
//             return NotFound(new
//             {
//                 Message = $"Item with Id {id} not found."
//             });
//         }

//         return Ok(new
//         {
//             Message = "Item deleted successfully."
//         });
//     }
// }