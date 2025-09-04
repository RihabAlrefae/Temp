using EmployeeCoPilot.API.DatabaseEngine;
using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.NotificationManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.ReportsManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Data;
using System.Reflection;

namespace EmailApi.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class EmailController : ControllerBase
{

    private readonly HTMLTemplatesEngine _hTMLTemplatesEngine;

    private readonly CacheService _cacheService;
    private readonly AppSettings _appSettings;

    private readonly IWebHostEnvironment _env;

    public EmailController(ApplicationUIManager applicationUIManager,
    CacheService cacheService,
    HTMLTemplatesEngine hTMLTemplatesEngine, IOptions<AppSettings> appSettings, IWebHostEnvironment env)
    {
        _hTMLTemplatesEngine = hTMLTemplatesEngine;
        _cacheService = cacheService;
        _appSettings = appSettings.Value;
        _env = env;
    }

    [HttpPost(Name = "GenerateReport")]
    public IActionResult GenerateReport(int reportID)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();
        using (var businessLogic = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.NOTIFICATION_QUEUE, null, null) as NotificationQueueBusinessLogic)
        {
            var reportDefinitonBusinessLogic = new ReportDefinitionBusinessLogic(businessLogic.Context, businessLogic.BusinessValidationResults);
            var reportDefinition = reportDefinitonBusinessLogic.GetByReportCode(reportID, -1) as ReportsDefinition;

            string methodName = reportDefinition.ProcessingMethodName;
            if (string.IsNullOrWhiteSpace(methodName))
            {
                methodName = "DefaultReportProcessor"; // Fallback to the default method
            }

            var methodToCall = typeof(EmailController).GetMethod(methodName,
    BindingFlags.NonPublic | BindingFlags.Instance);

            DataTable dataTable = (DataTable)methodToCall.Invoke(this, new object[] { reportDefinition }); ;

            if (dataTable == null || dataTable.Rows == null || dataTable.Rows.Count == 0)
            {
                return Ok();
            }

            string html = _hTMLTemplatesEngine.GetHtmlTemplate(reportDefinition.ReportHTMLPath);
            html = _hTMLTemplatesEngine.BindHTMLData(html, dataTable);
            html= _hTMLTemplatesEngine.TranslateHTML(html);

            var reportSubscriptionBusinessLogic = new ReportSubscriptionBusinessLogic(businessLogic.Context, businessLogic.BusinessValidationResults);
            var reportSubscriptions = reportSubscriptionBusinessLogic.GetAllByReportDefinitionID(reportID, -1);
            foreach (ReportSubscription item in reportSubscriptions)
            {
                NotificationQueue notificationQueue = new NotificationQueue // Add Array to the table 
                {
                    EmailTo = item.EmailTo,
                    CCTo = item.CCTo,
                    BodyHTML = html,
                    Subject = reportDefinition.ReportSubject,
                    Status = "Pending"
                };

                businessLogic.Save(notificationQueue, -1);

            }

            return Ok();
        }
    }

    // --- THE DEFAULT METHOD ---
    // This method will be called if ProcessingMethodName is NULL.
    private DataTable DefaultReportProcessor(ReportsDefinition report)
    {
        string queryStatement = string.Empty; // TODO- rihab Check null reportDefinision
        if (report != null && !string.IsNullOrEmpty(report.ReportQuery))
        {
            StreamReader streamReader = new StreamReader(_env.ContentRootPath + _appSettings.QueryStatementsPath + report.ReportQuery);
            queryStatement = streamReader.ReadToEnd().ToUpper();
            streamReader.Close();
        }
        QueryExecuter queryExecuter = new QueryExecuter(_cacheService);
        return queryExecuter.ExecuteQuery(queryStatement, QueryTargetServer.Oracle, -1);
    }
    private DataTable TopEarnerReportProcessor(ReportsDefinition report)
    {
        // This method can contain specialized logic.
        // For example, it might add a dynamic filter to the query.
        Query query = new Query();

        List<CardFilter> appliedFilters = new List<CardFilter>();
        string modifiedQuery = BuildQueryStatement(query, appliedFilters);// report.ReportQuery + " WHERE ROWNUM <= 3"; // Example modification

        QueryExecuter queryExecuter = new QueryExecuter(_cacheService);
        // Or it could call a completely different service, or enrich the data.
        DataTable results = queryExecuter.ExecuteQuery(modifiedQuery, QueryTargetServer.Oracle, -1);


        return results;
    }

    private string BuildQueryStatement(Query query, List<CardFilter> appliedFilters)
    {

        string queryStatement = string.Empty; ;

        queryStatement = query.BasicQueryStatement;

        //Convert the requested card filters to filter data dictionary
        //Prepare for the filters
        List<QueryFilter> requiredFilters = query.Filters.Where(f => f.FilterConfiguration.IsRequired == true).ToList();
        string whereClause = string.Empty;


        //loop on each required filter and grap the value from the user input or else add it with the default value
        foreach (QueryFilter filter in requiredFilters)
        {
            if (filter.FilterConfiguration.Type == FilterType.PlaceHolder)
            {
                queryStatement = queryStatement.Replace(filter.PlaceHolder, filter.FilterConfiguration.DefaultValue);
                appliedFilters.Add(new CardFilter { FilterCode = filter.Code, FilterValue = filter.FilterConfiguration.DefaultValue });
            }
            else
            {
                if (filter.FilterConfiguration.DefaultValue != "NULL")
                {
                    CardFilter cardFilter = new CardFilter { FilterCode = filter.Code, FilterValue = filter.FilterConfiguration.DefaultValue };

                    string filterValue = ConstructFilterValue(cardFilter, filter);

                    whereClause += filter.FilterStatement.Replace("[VALUE]", filterValue);
                    appliedFilters.Add(new CardFilter { FilterCode = filter.Code, FilterValue = filterValue });
                }
            }
        }
        //Now we need to add the extra filter given by the user


        queryStatement = queryStatement.Replace("[WHERE_CLAUSE]", whereClause);

        //check for the group by
        string groupByStatement = string.Empty;
        if (queryStatement.ToLower().IndexOf("group by") == -1 && !string.IsNullOrEmpty(query.DefaultGroupBy))
        {
            groupByStatement += " GROUP BY ";
        }

        if (!string.IsNullOrEmpty(query.DefaultGroupBy))
        {
            QueryGroupBy queryGroupBy = query.GroupsBy.FirstOrDefault(g => g.Code == query.DefaultGroupBy);


        }

        queryStatement = queryStatement.Replace("[GROUP_BY]", groupByStatement);



        if (query.GroupsBy != null)
        {
            foreach (QueryGroupBy queryGroup in query.GroupsBy)
            {
                if (queryGroup.Filters != null)
                {
                    foreach (QueryGroupByFilter queryGroupByFilter in queryGroup.Filters)
                    {
                        queryStatement = queryStatement.Replace(queryGroupByFilter.PlaceHolder, queryGroupByFilter.OffValue);
                    }
                }
            }
        }

        return queryStatement;

    }


    private string ConstructFilterValue(CardFilter filter, QueryFilter queryFilter)
    {
        if (queryFilter != null)
        {
            switch (queryFilter.FilterConfiguration.Type)
            {
                case FilterType.Date:
                    string toDate = DateTime.Now.ToString("yyyy-MM-dd");
                    int days = 0;
                    //it means main order
                    if (int.TryParse(filter.FilterValue, out days))
                    {
                        string fromDate = DateTime.Now.AddDays(-1 * int.Parse(filter.FilterValue)).ToString("yyyy-MM-dd");
                        if (days == 1)
                        {
                            //it is jsut yesterday
                            toDate = fromDate;
                        }
                        return string.Format(" TRUNC(TO_DATE('{0}', 'YYYY-MM-DD')) AND TRUNC(TO_DATE('{1}', 'YYYY-MM-DD'))", fromDate, toDate);
                    }
                    else
                    {
                        //it means sub order
                        return filter.FilterValue;
                    }
                    break;
                case FilterType.ConstantValue:
                    return filter.FilterValue;
                    break;
                default:
                    break;
            }
        }

        return string.Empty;
    }
}
