using AutoMapper;
using Product_Management.Application.DTOs;
using Product_Management.Application.Interfaces;
using Product_Management.Domain.Entities;

namespace Product_Management.Application.Services;

public class ItemService : IItemService
{
    private readonly IItemRepository _itemRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ItemService(
        IItemRepository itemRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _itemRepository = itemRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ItemDto>> GetAllItemsAsync()
    {
        var items = await _itemRepository.GetAllAsync();

        return _mapper.Map<IEnumerable<ItemDto>>(items);
    }

    public async Task<ItemDto?> GetItemByIdAsync(int id)
    {
        var item = await _itemRepository.GetByIdAsync(id);

        if (item == null)
            return null;

        return _mapper.Map<ItemDto>(item);
    }

   public async Task<ItemDto> CreateItemAsync(CreateItemDto createItemDto)
{
    var item = _mapper.Map<Item>(createItemDto);

    await _itemRepository.AddAsync(item);

    await _unitOfWork.SaveChangesAsync();

    return _mapper.Map<ItemDto>(item);
}
    public async Task<bool> UpdateItemAsync(int id, UpdateItemDto updateItemDto)
    {
        var item = await _itemRepository.GetByIdAsync(id);

        if (item == null)
            return false;

        item.Quantity = updateItemDto.Quantity;

        _itemRepository.Update(item);

        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteItemAsync(int id)
    {
        var item = await _itemRepository.GetByIdAsync(id);

        if (item == null)
            return false;

        _itemRepository.Delete(item);

        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}