using EmployeeCoPilot.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;


namespace EmployeeCoPilot.API.Controllers;


[ApiController]
[Route("[controller]/[action]")]
public class QueryEngineController : ControllerBase
{

    private readonly AppSettings _appSettings;

    private readonly ILogger<InitializationController> _logger;
    private readonly IWebHostEnvironment _env;

    public QueryEngineController(ILogger<InitializationController> logger, IOptions<AppSettings> appSettings, IWebHostEnvironment env)
    {
        _logger = logger;
        _appSettings = appSettings.Value;
        _env = env;
    }

    //[HttpPost(Name = "ExecuteQueryByCode")]
    //public ChartUIBuilderResponse ExecuteQueryByCode(QueryChartUIBuilderRequest queryChartUIBuilderRequest)
    //{
    //    //string queryDefintionsPath = _appSettings.QueryDefinitionsPath;

    //    DBQueryBuilder queryBuilder = new DBQueryBuilder(_appSettings, _env);
    //    ChartUIBuilderEngine chartUIBuilder = new ChartUIBuilderEngine(_appSettings, _env);
    //    QueryExecuter queryExecuter = new QueryExecuter();

    //    string queryStatement = queryBuilder.BuildQueryStatement(queryChartUIBuilderRequest,null);

    //    DataTable dataTable = queryExecuter.ExecuteQuery(queryStatement);

    //    ChartUIBuilderResponse chartUIBuilderResponse = chartUIBuilder.BuildChartUI(queryChartUIBuilderRequest.QueryCode, dataTable);

    //    HTMLTemplatesEngine hTMLTemplatesEngine = new HTMLTemplatesEngine(_appSettings, _env);

    //    string htmlTemplate = hTMLTemplatesEngine.GetHtmlTemplate("");

    //    htmlTemplate = hTMLTemplatesEngine.BindHTMLData(htmlTemplate, dataTable);

    //    chartUIBuilderResponse.CommonResponseMessage = htmlTemplate;

    //    return chartUIBuilderResponse;
    //}
}
