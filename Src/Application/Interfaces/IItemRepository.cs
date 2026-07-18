using Product_Management.Domain.Entities;

namespace Product_Management.Application.Interfaces;

public interface IItemRepository
{
    Task<IEnumerable<Item>> GetAllAsync();

    Task<Item?> GetByIdAsync(int id);

    Task AddAsync(Item item);

    void Update(Item item);

    void Delete(Item item);
}