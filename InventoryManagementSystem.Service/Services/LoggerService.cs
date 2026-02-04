using InventoryManagementSystem.Repository.Models;
using InventoryManagementSystem.Repository.Interfaces;
using InventoryManagementSystem.Service.Interfaces;

namespace InventoryManagementSystem.Service.Services;

public class LoggerService : ILoggerService
{
    public void LogMessage(string str)
    {
        // TODO: Log in a file or DB
        Console.WriteLine("LOG: "+str);
    }
}