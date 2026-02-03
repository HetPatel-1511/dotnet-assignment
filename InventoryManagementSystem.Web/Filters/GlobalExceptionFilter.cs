using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace InventoryManagementSystem.Web.Filters;
public class GlobalExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        // Log exception (console for now)
        Console.WriteLine(context.Exception.Message);

        // Return friendly error response
        context.Result = new ViewResult
        {
            ViewName = "Error"
        };

        context.ExceptionHandled = true;
    }
}
