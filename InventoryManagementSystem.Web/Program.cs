using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Repository.Interfaces;
using InventoryManagementSystem.Repository.Repos;
using InventoryManagementSystem.Repository.Data;
using InventoryManagementSystem.Service.Interfaces;
using InventoryManagementSystem.Service.Services;
using InventoryManagementSystem.Web.Filters;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString, b => b.MigrationsAssembly("InventoryManagementSystem.Web"))
);

builder.Services.AddSingleton<ILoggerService, LoggerService>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<GlobalExceptionFilter>();
});


var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpMethodOverride();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseMiddleware<LoggingMiddleware>();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
