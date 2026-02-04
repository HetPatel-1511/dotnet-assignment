using InventoryManagementSystem.Service.Interfaces;
using InventoryManagementSystem.Repository.Models;
using Microsoft.AspNetCore.Mvc;


public class InventoryController : Controller
{
    private readonly IInventoryService _service;

    public InventoryController(IInventoryService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var items = await _service.GetAllAsync();
        return View(items);
    }

    public IActionResult Create()
    {
        return View();
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return View(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Inventory inventory)
    {
        if (!ModelState.IsValid)
            return View(inventory);

        await _service.AddAsync(inventory);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Inventory inventory)
    {
        await _service.UpdateAsync(inventory);
        return RedirectToAction("Index");
    }
}
