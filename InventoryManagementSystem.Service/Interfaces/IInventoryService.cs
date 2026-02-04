using InventoryManagementSystem.Repository.Models;

namespace InventoryManagementSystem.Service.Interfaces;
public interface IInventoryService
{
    Task<List<Inventory>> GetAllAsync(); 
    Task<Inventory> GetByIdAsync(int id); 
    Task AddAsync(Inventory inventory);
    Task UpdateAsync(Inventory inventory);
    Task DeleteAsync(int id);
}