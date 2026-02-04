using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace InventoryManagementSystem.Web.Filters;
public class GlobalExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        Console.WriteLine(context.Exception.Message);
        context.Result = new ViewResult
        {
            ViewName = "Error"
        };

        context.ExceptionHandled = true;
    }
}
