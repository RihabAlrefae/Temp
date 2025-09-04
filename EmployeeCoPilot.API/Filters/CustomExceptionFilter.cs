using System.Net;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EmployeeCoPilot.API.Filters;

public class CustomExceptionFilter : IExceptionFilter
{
    private readonly ApplicationUIManager _applicationUIManager;
    private readonly UIContent _uIContent;
    private readonly CacheService _cacheService; 

    public CustomExceptionFilter(ApplicationUIManager applicationUIManager,
        UIContent uIContent,
        CacheService cacheService)
    {
        _uIContent = uIContent;
        _cacheService = cacheService;
        _applicationUIManager = applicationUIManager;
    }
    public void OnException(ExceptionContext context)
    {
        //TODO: Check if Login Failed for some reason , Behavior
        string controllerName = string.Empty;
        string actionName = string.Empty;
        string logContext = string.Empty;
        if (context.ActionDescriptor is ControllerActionDescriptor controllerActionDescriptor)
        {
            controllerName = controllerActionDescriptor.ControllerName;
            actionName = controllerActionDescriptor.ActionName;
            logContext = $"{controllerName}/{actionName}"; // Combine them for logging
        }

        int exceptionLogId = new UIHelpers(_cacheService).CreateExceptionLog(context.Exception, logContext, _applicationUIManager.CurrentUserAccount.UserAccountID);

        _uIContent.HTML = ApplicationUIManager.UIConstants.SYSTEM_ERROR;
        _uIContent.ObjectId = exceptionLogId.ToString();

        context.Result = new OkObjectResult(_uIContent);
        context.HttpContext.Response.StatusCode = (int)HttpStatusCode.OK;
        context.ExceptionHandled = true;
    }
}

