using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Repository.Models;
namespace InventoryManagementSystem.Repository.Data;

public class ApplicationDbContext: DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options) 
    {    }
 
    public DbSet<Inventory> Inventories { get; set; }
}
