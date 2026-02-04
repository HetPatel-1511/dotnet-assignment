
using InventoryManagementSystem.Service.Interfaces;
using Microsoft.Identity.Client;

public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILoggerService _logger;

    public LoggingMiddleware(RequestDelegate next, ILoggerService logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var method = context.Request.Method;
        var path = context.Request.Path;
        var time = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

        var logMessage = $"[{time}] {method} {path}";

        _logger.LogMessage(logMessage);


        await _next(context);
    }
}