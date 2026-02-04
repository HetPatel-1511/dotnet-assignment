using InventoryManagementSystem.Repository.Models;
using InventoryManagementSystem.Repository.Interfaces;
using InventoryManagementSystem.Service.Interfaces;

namespace InventoryManagementSystem.Service.Services;

public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _repository;

    public InventoryService(IInventoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Inventory>> GetAllAsync()
        => await _repository.GetAllAsync();

    public async Task<Inventory> GetByIdAsync(int id)
    {
        var inventory = await _repository.GetByIdAsync(id);
        if (inventory==null)
        {
            throw new Exception("Product not found");
        }
        return inventory;
    }

    public async Task AddAsync(Inventory inventory)
    {
        if (inventory.Quantity < 0)
            throw new Exception("Quantity cannot be negative");

        if (inventory.Price <= 0)
            throw new Exception("Price must be greater than zero");

        inventory.CreatedAt = DateTime.UtcNow;

        await _repository.AddAsync(inventory);
    }

    public async Task UpdateAsync(Inventory inventory)
    {
        if (inventory.Quantity < 0)
            throw new Exception("Quantity cannot be negative");
            
        if (inventory.Price <= 0)
            throw new Exception("Price must be greater than zero");

        await _repository.UpdateAsync(inventory);
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}