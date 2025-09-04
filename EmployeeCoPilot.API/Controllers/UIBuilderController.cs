using ClosedXML.Excel;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCopilotEngine;
using HtmlAgilityPack;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace EmployeeCoPilot.API.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class UIBuilderController : ControllerBase
{
    private readonly AppSettings _appSettings;

    private readonly ILogger<InitializationController> _logger;
    private readonly IWebHostEnvironment _env;
    private readonly CacheService _cacheService;
    private readonly IHttpContextAccessor _httpContextAccessor;



    public UIBuilderController(ILogger<InitializationController> logger,
        IOptions<AppSettings> appSettings, IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor, CacheService cacheService)
    {
        _logger = logger;
        _appSettings = appSettings.Value;
        _env = env;
        _httpContextAccessor = httpContextAccessor;
        _cacheService = cacheService;
    }

    [HttpPost(Name = "GetWorkspacesList")]
    public IActionResult GetWorkspacesList(BaseRequestMessage baseRequestMessage)
    {
        RequestValidationResult requestValidationResult = ValidateRequest(baseRequestMessage);

        if (requestValidationResult.ErrorCodes.Count > 0)
        {
            return BadRequest(new { errorCodes = requestValidationResult.ErrorCodes });
        }
        else
        {
            HTMLTemplatesEngine hTMLTemplatesEngine = new HTMLTemplatesEngine(_appSettings, _env, _cacheService);

            string html = hTMLTemplatesEngine.GetWorkspaces();

            BaseResponseMessage baseResponseMessage = new BaseResponseMessage();
            baseResponseMessage.CommonResponseMessage = html;

            return Ok(baseResponseMessage);
        }


        //    HTMLTemplatesEngine hTMLTemplatesEngine = new HTMLTemplatesEngine(_appSettings, _env, _cacheService);

        //    string html = hTMLTemplatesEngine.GetWorkspaces();

        //    BaseResponseMessage baseResponseMessage = new BaseResponseMessage();
        //    baseResponseMessage.CommonResponseMessage = html;

        //    return Ok(baseResponseMessage);
    }

    [HttpPost(Name = "GetWorkspaceByCode")]
    public IActionResult GetWorkspaceByCode(BaseRequestMessage baseRequestMessage)
    {

        RequestValidationResult requestValidationResult = ValidateRequest(baseRequestMessage);

        requestValidationResult.ErrorCodes = new List<string>();

        if (requestValidationResult.ErrorCodes.Count > 0)
        {
            return BadRequest(new { errorCodes = requestValidationResult.ErrorCodes });
        }
        else
        {
            HTMLTemplatesEngine hTMLTemplatesEngine = new HTMLTemplatesEngine(_appSettings, _env, _cacheService);

            string html = hTMLTemplatesEngine.GetWorkspaceByCode(baseRequestMessage.CommonRequestMessage);

            BaseResponseMessage baseResponseMessage = new BaseResponseMessage();

            baseResponseMessage.CommonResponseMessage = html;

            return Ok(baseResponseMessage);
        }
    }

    [HttpPost(Name = "GetAggregationsByGroupByCode")]
    public IActionResult GetAggregationsByGroupByCode(AggregationsByGroupByCodeRequest aggregationsByGroupByCodeRequest)
    {
        RequestValidationResult requestValidationResult = ValidateRequest(aggregationsByGroupByCodeRequest);

        if (requestValidationResult.ErrorCodes.Count > 0)
        {
            return BadRequest(new { errorCodes = requestValidationResult.ErrorCodes });
        }
        else
        {
            HTMLTemplatesEngine hTMLTemplatesEngine = new HTMLTemplatesEngine(_appSettings, _env, _cacheService);

            string html = hTMLTemplatesEngine.GetAggregationsByGroupByCode(aggregationsByGroupByCodeRequest);

            BaseResponseMessage baseResponseMessage = new BaseResponseMessage();
            baseResponseMessage.CommonResponseMessage = html;

            return Ok(baseResponseMessage);
        }
    }

    [HttpPost(Name = "BuildCardByCode")]
    public IActionResult BuildCardByCode(CardBuilderRequest cardBuilderRequest)
    {
        RequestValidationResult requestValidationResult = ValidateRequest(cardBuilderRequest);

        if (requestValidationResult.ErrorCodes.Count > 0)
        {
            return BadRequest(new { errorCodes = requestValidationResult.ErrorCodes });
        }
        else
        {
            BarChartCardBuilderResponse cardBuilderResponse = new BarChartCardBuilderResponse();

            if (cardBuilderRequest != null)
            {
                HTMLTemplatesEngine hTMLTemplatesEngine = new HTMLTemplatesEngine(_appSettings, _env, _cacheService);

                cardBuilderRequest.OperatingUserAccount = requestValidationResult.OperatingUserAccount;

                cardBuilderResponse = hTMLTemplatesEngine.BuildHTMLByCode(cardBuilderRequest).BarChartCardBuilderResponse;
            }

            return Ok(cardBuilderResponse);
        }
    }

    [HttpPost(Name = "ExecuteOrder")]
    public IActionResult ExecuteOrder(OrderContainerRequest orderContainerRequest)
    {
        RequestValidationResult requestValidationResult = ValidateRequest(orderContainerRequest);

        try
        {
            if (requestValidationResult.ErrorCodes.Count > 0)
            {
                return BadRequest(new { errorCodes = requestValidationResult.ErrorCodes });
            }
            else
            {
                orderContainerRequest.OperatingUserAccount = requestValidationResult.OperatingUserAccount;

                BarChartCardBuilderResponse orderExecutionResponse = new UIOrderEngine(_appSettings, _env, _cacheService).ExecuteOrder(orderContainerRequest);

                return Ok(orderExecutionResponse);
            }
        }
        catch (Exception ex)
        {
            new UIHelpers(_cacheService).CreateExceptionLog(ex, UIHelpers.FunctionalityCodes.EXECUTING_ORDER, orderContainerRequest.OperatingUserAccount.UserAccountID);
            return BadRequest(new BarChartCardBuilderResponse());
        }
    }

    private RequestValidationResult ValidateRequest(BaseRequestMessage baseRequestMessage, bool authenticateUserfromDB = true)
    {
        RequestValidationResult requestValidationResult = new RequestValidationResult();

        requestValidationResult.ErrorCodes = new List<string>();
        
        var headers = _httpContextAccessor.HttpContext?.Request.Headers;

        if (headers == null || !headers.ContainsKey("userprofile"))
        {
            requestValidationResult.ErrorCodes.Add(UIHelpers.ErrorCodes.UNAUTHENTICATED_USER);
        }
        else
        {
            try
            {
                EncrypterEngine encrypterEngine = new EncrypterEngine();

                string encryptedUserProfile = headers["userprofile"][0];

                string decryptedUserProfile = encrypterEngine.DecryptString(encryptedUserProfile, _appSettings.EncryptionKey);

                UserAccountProfile userAccountProfile = JsonConvert.DeserializeObject<UserAccountProfile>(decryptedUserProfile);

                string userName = userAccountProfile.Username;

                if (authenticateUserfromDB)
                {
                    using (UserAccountBusinessLogic userAccountBusinessLogic = new UserAccountBusinessLogic())
                    {
                        UserAccount userAccount = userAccountBusinessLogic.AuthenticateUser(userName);

                        if (userAccount.BusinessValidationResults.Count(v => v.ValidationCode == UIHelpers.ErrorCodes.UNAUTHENTICATED_USER) > 0)
                        {
                            requestValidationResult.ErrorCodes.Add(UIHelpers.ErrorCodes.UNAUTHENTICATED_USER);
                        }
                        else
                        {
                            requestValidationResult.OperatingUserAccount = userAccount;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                new UIHelpers(_cacheService).CreateExceptionLog(ex, UIHelpers.FunctionalityCodes.READING_USER_NAME_FROM_HEADER, -1);

                requestValidationResult.ErrorCodes.Add(UIHelpers.ErrorCodes.INVALID_USER);
            }
        }

        return requestValidationResult;
    }

    private RequestValidationResult OldValidateRequest(BaseRequestMessage baseRequestMessage, bool authenticateUserfromDB = true)
    {
        RequestValidationResult requestValidationResult = new RequestValidationResult();

        requestValidationResult.ErrorCodes = new List<string>();

        if (baseRequestMessage == null || string.IsNullOrEmpty(baseRequestMessage.ClientId))
        {
            requestValidationResult.ErrorCodes.Add(UIHelpers.ErrorCodes.UNAUTHENTICATED_USER);
        }
        else
        {
            try
            {
                EncrypterEngine encrypterEngine = new EncrypterEngine();

                string encryptedUserName = baseRequestMessage.ClientId;

                string decryptedUserName = encrypterEngine.DecryptString(encryptedUserName, _appSettings.EncryptionKey);

                string userName = decryptedUserName.Split('|')[0];

                if (authenticateUserfromDB)
                {
                    using (UserAccountBusinessLogic userAccountBusinessLogic = new UserAccountBusinessLogic())
                    {
                        UserAccount userAccount = userAccountBusinessLogic.AuthenticateUser(userName);

                        if (userAccount.BusinessValidationResults.Count(v => v.ValidationCode == UIHelpers.ErrorCodes.UNAUTHENTICATED_USER) > 0)
                        {
                            requestValidationResult.ErrorCodes.Add(UIHelpers.ErrorCodes.UNAUTHENTICATED_USER);
                        }
                        else
                        {
                            requestValidationResult.OperatingUserAccount = userAccount;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                new UIHelpers(_cacheService).CreateExceptionLog(ex, UIHelpers.FunctionalityCodes.READING_USER_NAME_FROM_HEADER, -1);

                requestValidationResult.ErrorCodes.Add(UIHelpers.ErrorCodes.INVALID_USER);
            }
        }

        return requestValidationResult;
    }

    [HttpPost(Name = "MatchOrder")]
    public IActionResult MatchOrder(OrderContainerRequest orderContainerRequest)
    {
        RequestValidationResult requestValidationResult = ValidateRequest(orderContainerRequest, authenticateUserfromDB: false);


        if (requestValidationResult.ErrorCodes.Count > 0)
        {
            return BadRequest(new { errorCodes = requestValidationResult.ErrorCodes });
        }
        else
        {
            string orderExecutionResponse = new UIOrderEngine(_appSettings, _env, _cacheService).MatchOrder(orderContainerRequest);

            BarChartCardBuilderResponse barChartCardBuilderResponse = new BarChartCardBuilderResponse();

            barChartCardBuilderResponse.CardHTML = orderExecutionResponse;

            return Ok(barChartCardBuilderResponse);
        }
    }

    [HttpPost(Name = "DownloadTableExcelsheet")]
    public IActionResult DownloadTableExcelsheet(BaseRequestMessage baseRequestMessage)
    {
        try
        {
            var htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(baseRequestMessage.CommonRequestMessage);
            var table = htmlDoc.DocumentNode.SelectSingleNode("//table");

            if (table == null)
            {
                return BadRequest("No valid table found in the provided HTML.");
            }

            // Create an Excel file in a MemoryStream
            var stream = new MemoryStream();
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Sheet1");
                int currentRow = 1;

                var thead = table.SelectSingleNode("//thead");
                if (thead != null)
                {
                    foreach (var row in thead.SelectNodes(".//tr"))
                    {
                        int currentColumn = 1;
                        foreach (var cell in row.SelectNodes("th|td"))
                        {
                            worksheet.Cell(currentRow, currentColumn).Value = cell.InnerText.Trim();
                            currentColumn++;
                        }
                        currentRow++;
                    }
                }

                // Handle <tbody> rows
                var tbody = table.SelectSingleNode("//tbody");
                if (tbody != null)
                {
                    foreach (var row in tbody.SelectNodes(".//tr"))
                    {
                        int currentColumn = 1;
                        foreach (var cell in row.SelectNodes("td|th"))
                        {
                            worksheet.Cell(currentRow, currentColumn).Value = cell.InnerText.Trim();
                            currentColumn++;
                        }
                        currentRow++;
                    }
                }

                // Handle rows directly under <table> (if no <thead> or <tbody> is used)
                var directRows = table.SelectNodes(".//tr");
                if (directRows != null && (thead == null && tbody == null))
                {
                    foreach (var row in directRows)
                    {
                        int currentColumn = 1;
                        foreach (var cell in row.SelectNodes("td|th"))
                        {
                            worksheet.Cell(currentRow, currentColumn).Value = cell.InnerText.Trim();
                            currentColumn++;
                        }
                        currentRow++;
                    }
                }

                workbook.SaveAs(stream);
            }

            // Reset stream position
            stream.Position = 0;

            string excelName = $"SampleData-{DateTime.Now:yyyyMMddHHmmss}.xlsx";

            // Return the file
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
        }
        catch (Exception ex)
        {
            // Log the exception (optional)
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
