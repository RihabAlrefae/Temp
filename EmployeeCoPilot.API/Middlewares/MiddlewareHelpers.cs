using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.API.Middlewares;

public static class MiddlewareHelpers
{
    public static async Task<FormContent> ReadFormContent(HttpRequest request)
    {
        request.EnableBuffering();
        using (var reader = new StreamReader(request.Body, System.Text.Encoding.UTF8, true, 1024, true))
        {
            var body = await reader.ReadToEndAsync();
            request.Body.Position = 0;
            return Newtonsoft.Json.JsonConvert.DeserializeObject<FormContent>(body);
        }
    }

    public static async Task WriteUnauthorizedResponse(HttpContext context)
    {
        context.Response.StatusCode = 403;
        await context.Response.WriteAsync(ApplicationUIManager.UIConstants.NOT_AUTHORIZED);
    }
}
