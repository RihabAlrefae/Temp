using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.DataAccess.Models;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json.Serialization;

namespace EmployeeCoPilot.API.ActionFilters;

public class FeatureAuthorizeAttribute : ActionFilterAttribute
{
    private readonly string[] _requiredFeatureCodes; // Now an array
    public FeatureAuthorizeAttribute(params string[] requiredFeatureCodes)
    {
        _requiredFeatureCodes = requiredFeatureCodes ?? []; // Initialize to empty array if null
    }

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var httpContext = context.HttpContext;
        var applicationUIManager = httpContext.RequestServices.GetService<ApplicationUIManager>();
        var uIContent = httpContext.RequestServices.GetService<UIContent>() ?? new UIContent();


        UserAccount currentUserAccount = applicationUIManager.CurrentUserAccount;
        string requestFormCode = httpContext.Items["FormCode"] as string;

        //TODO : Chenage Logic to : it Has to have all features to allow proceed
        List<string> authorizedFeatures = applicationUIManager.GetAllAuthorizedFeature(requestFormCode, currentUserAccount.UserAccountID);
        bool isAuthorized = false;
        if (_requiredFeatureCodes.Length > 0)
        {
            // It returns true if all elements in _requiredFeatureCodes satisfy the condition
            isAuthorized = _requiredFeatureCodes.All(requiredFeature => authorizedFeatures.Contains(requiredFeature));
        }

        if (!isAuthorized)
        {
            uIContent.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;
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

        await next();
    }
}
