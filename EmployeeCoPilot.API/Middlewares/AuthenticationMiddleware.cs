using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.DataAccess.Models;
using Newtonsoft.Json.Serialization;

namespace EmployeeCoPilot.API.Middlewares;

public class AuthenticationMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;

    public async Task Invoke(HttpContext httpContext)
    {
        using (var scope = httpContext.RequestServices.CreateScope())
        {
            var applicationUIManager = scope.ServiceProvider.GetRequiredService<ApplicationUIManager>();

            if (httpContext.Request.Path.StartsWithSegments("/Initialization/GetFormInit") ||
                httpContext.Request.Path.StartsWithSegments("/UserManagement/Authenticate") ||// Adjust as needed 
                httpContext.Request.Path.StartsWithSegments("/BusinessEntityDocument") ||
                httpContext.Request.Path.StartsWithSegments("/CareerPath") || // Adjust as needed 
                httpContext.Request.Path.StartsWithSegments("/ServiceCatalogueRequest/UploadDocument") || // Adjust as needed 
                httpContext.Request.Path.StartsWithSegments("/ServiceCatalogueRequest/DownloadBusinessEntityDocument")|| // Adjust as needed 
                httpContext.Request.Path.StartsWithSegments("/ServiceCatalogueRequest/DownloadTrailDocument") || // Adjust as needed 
                httpContext.Request.Path.StartsWithSegments("/Appointment") ||
                httpContext.Request.Path.StartsWithSegments("/swagger") ||
                httpContext.Request.Path.StartsWithSegments("/TestReport") ||
                httpContext.Request.Path.StartsWithSegments("/Email/GenerateReport")||
                httpContext.Request.Path.StartsWithSegments("/UIBuilder")
                ) 
            {
                await _next(httpContext);
                return;
            }

            var formContent = await MiddlewareHelpers.ReadFormContent(httpContext.Request);
            if ( formContent == null ||
                !applicationUIManager.AuthenticateRequest(formContent.FormEncoder))
            {
                // httpContext.Response.Redirect("/Login.html");

                var uIContent = new UIContent();
                uIContent.HTML = ApplicationUIManager.UIConstants.SESSION_EXPIRED;
                uIContent.CallbackURL = "/Login.html";

                httpContext.Response.ContentType = "application/json";
                httpContext.Response.StatusCode = 200;  

                //  Serialize the UIContent object to JSON and write it to the response.
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(uIContent, new Newtonsoft.Json.JsonSerializerSettings()
                {
                    ContractResolver = new DefaultContractResolver()
                    {
                        NamingStrategy = new CamelCaseNamingStrategy()
                    }
                });
                await httpContext.Response.WriteAsync(json);
                return;
            }
            string[] formEncoderFragments = applicationUIManager.DecodeFormEncode(formContent.FormEncoder);

           // httpContext.Items["CurrentUserAccount"] = applicationUIManager.CurrentUserAccount;
            httpContext.Items["FormEncoder"] = formContent.FormEncoder;
            httpContext.Items["FormCode"] = formEncoderFragments[0];
            httpContext.Items["ObjectId"] = formEncoderFragments[1];
        }

        await _next(httpContext);

    }
}

// Extension method used to add the middleware to the HTTP request pipeline.
public static class AuthenticationMiddlewareExtensions
{
    public static IApplicationBuilder UseAuthenticationMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<AuthenticationMiddleware>();
    }
}
