using InventoryManagementSystem.Repository.Models;

namespace InventoryManagementSystem.Repository.Interfaces;
public interface IInventoryRepository
{
    Task<List<Inventory>> GetAllAsync();
    Task<Inventory> GetByIdAsync(int id);
    Task AddAsync(Inventory inventory);
    Task UpdateAsync(Inventory inventory);
    Task DeleteAsync(int id);
}