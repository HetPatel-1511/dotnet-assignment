using InventoryManagementSystem.Repository.Data;
using InventoryManagementSystem.Repository.Interfaces;
using InventoryManagementSystem.Repository.Models;
using Microsoft.EntityFrameworkCore;
 
namespace InventoryManagementSystem.Repository.Repos; 
 
public class InventoryRepository : IInventoryRepository
{ 
    private readonly ApplicationDbContext _context;
 
    public InventoryRepository(ApplicationDbContext context) 
    { 
        _context = context;
    } 

    public async Task<List<Inventory>> GetAllAsync()
    {
        return await _context.Inventories.ToListAsync();
    }

    public async Task<Inventory> GetByIdAsync(int id)
    {
        return await _context.Inventories.FirstOrDefaultAsync(i=>i.Id==id);
    }
 
    public async Task AddAsync(Inventory inventory)
    {
        _context.Inventories.Add(inventory);
        await _context.SaveChangesAsync();
    }
    
    public async Task UpdateAsync(Inventory inventory)
    {
        _context.Inventories.Update(inventory);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _context.Inventories.FindAsync(id);
        if (item != null)
        {
            _context.Inventories.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
} 