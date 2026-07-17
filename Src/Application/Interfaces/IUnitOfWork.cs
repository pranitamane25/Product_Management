namespace Product_Management.Application.Interfaces;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
}