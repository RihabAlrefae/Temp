using ClosedXML.Excel;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.API.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class InitializationController(UIContent uIContent,
    ApplicationUIManager applicationUIManager,
    CacheService cacheService) : ControllerBase
{
    private  UIContent _uIContent = uIContent;
    private readonly ApplicationUIManager _applicationUIManager = applicationUIManager;
    private readonly CacheService _cacheService = cacheService;

    [HttpGet(Name = "GetWeatherForecast")]
    public IActionResult Get()
    {

        //using (ApplicationFormBusinessLogic applicationFormBusinessLogic = new ApplicationFormBusinessLogic())
        //{
        //    ApplicationForm applicationForm = applicationFormBusinessLogic.GetByFormCode("ExecutionTrailReport", 1);
        //    return Ok(applicationForm);
        //}

        //Create a sample DataTable
        System.Data.DataTable dataTable = new System.Data.DataTable("SampleData");
        dataTable.Columns.Add("Id", typeof(int));
        dataTable.Columns.Add("Name", typeof(string));
        dataTable.Columns.Add("Date", typeof(DateTime));

        //Add some rows
        for (int i = 0; i < 8336; i++)
        {
            dataTable.Rows.Add(i + 1, "John Doe", DateTime.Now);
        }


        MemoryStream stream = new MemoryStream();
        using (var workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add("Sheet1");
            worksheet.Cell(1, 1).InsertTable(dataTable);
            workbook.SaveAs(stream);
        }

        // Reset stream position to ensure proper reading
        stream.Position = 0;

        string excelName = $"SampleData-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
        return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);

    }

    [HttpPost(Name = "GetFormInit")]
    public IActionResult GetFormInit(FormInitialization formInitialization)
    {
        FormInitContainer formInitContainer = new FormInitContainer();

        UserAccount currentUserAccount = _applicationUIManager.CurrentUserAccount;

        //Authorize the view feature
        List<string> authorizedFeatures = new List<string>();
        if (currentUserAccount != null)
        {
            authorizedFeatures = _applicationUIManager.GetAllAuthorizedFeature(formInitialization.FormCode, _applicationUIManager.CurrentUserAccount.UserAccountID);
        }


        if (authorizedFeatures.IndexOf(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW) == -1)
        {
            using (BusinessObjectBusinessLogic businessObjectBusinessLogic = new BusinessObjectBusinessLogic())
            {
                BusinessObject businessObject = businessObjectBusinessLogic.GetByBusinessObjectCode(formInitialization.FormCode, _applicationUIManager.CurrentUserAccount.UserAccountID) as BusinessObject;

                if (businessObject != null && businessObject.RequiresAuthentication)
                {
                    if (_applicationUIManager.CurrentUserAccount.UserAccountID == -1)
                    {
                        formInitContainer = new FormInitContainer();

                        formInitContainer.FormCode = ApplicationUIManager.UIConstants.SESSION_EXPIRED;

                        return Ok(formInitContainer);
                    }
                    else
                    {
                        formInitContainer.FormCode = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;

                        return Ok(formInitContainer);
                    }
                }
            }
        }

        string jsonValue = string.Empty;

        using (ApplicationFormBusinessLogic applicationFormBusinessLogic = new ApplicationFormBusinessLogic())
        {
            var applicationForm = applicationFormBusinessLogic.GetByFormCode(formInitialization.FormCode, currentUserAccount.UserAccountID);

            formInitContainer = new FormInitContainer();
            formInitContainer.FormTitle = applicationForm.FormTitle;
            formInitContainer.FormIcon = applicationForm.FormIcon;
            formInitContainer.JavascriptFileName = applicationForm.JavascriptFileName;
            formInitContainer.URL = applicationForm.InitializationURL;
            formInitContainer.FormCode = formInitialization.FormCode;
            formInitContainer.ObjectID = formInitialization.ObjectID;
            formInitContainer.FormEncoder = _applicationUIManager.GenerateFormEncoder(formInitialization.FormCode, formInitialization.ObjectID);

            ////Initialize the business entity factor
            BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

            BaseBusinessLogic businessEntityFactory = businessEntitiesFactoryEngine.GetBusinessEntityFactory(formInitContainer.FormCode, applicationFormBusinessLogic.Context, applicationFormBusinessLogic.BusinessValidationResults, _cacheService) as BaseBusinessLogic;

            BaseEntity baseEntity = businessEntityFactory.GetForFormInitialize(formInitContainer, currentUserAccount.UserAccountID);

            businessEntityFactory.ValidateBusinessEntityOnInit(baseEntity, formInitContainer.FormCode, currentUserAccount.UserAccountID);

            formInitContainer.ObjectInitializationData = baseEntity;

            //Set the action based on the entity status && validation errors

            if (formInitContainer.ObjectInitializationData == null ||
                ((BaseEntity)formInitContainer.ObjectInitializationData).BusinessValidationResults == null ||
                ((BaseEntity)formInitContainer.ObjectInitializationData).BusinessValidationResults.FirstOrDefault(e => e.ValidationType == ValidationResultType.Error) == null)
            {
                //Wrap the form in the relevant conainer
                if (applicationForm.ApplicationFormTypeCode == ApplicationUIManager.ApplicationFormTypeCodes.EDIT)
                {
                    string editFormContainer = _applicationUIManager.LoadHTML("\\ApplicationCommonComponents\\EditFormContainer.html"); //load the template

                    editFormContainer = editFormContainer.Replace("APPLICATION_FORM_CODE", applicationForm.FormCode);//replace the current form code

                    formInitContainer.ContentHTML = editFormContainer;//replace the _uIContent in the initialization container
                }

                if (!string.IsNullOrEmpty(applicationForm.ContentHTMLPath))
                {
                    if (!string.IsNullOrEmpty(formInitContainer.ContentHTML))
                    {
                        formInitContainer.ContentHTML = formInitContainer.ContentHTML.Replace("[CONTENT_HTML]", _applicationUIManager.LoadHTML(applicationForm.ContentHTMLPath));//embed the form _uIContent
                    }
                    else
                    {
                        formInitContainer.ContentHTML = _applicationUIManager.LoadHTML(applicationForm.ContentHTMLPath);
                    }


                    formInitContainer.ContentHTML = _applicationUIManager.PopulateHTMLData(formInitContainer.ContentHTML, formInitContainer.FormCode, baseEntity);

                    formInitContainer.ContentHTML = businessEntityFactory.AdjustFormMainActionsToEntityStatus(formInitContainer.ContentHTML, formInitialization.FormCode, baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);
                }

                if (!string.IsNullOrEmpty(applicationForm.ActionsHTML))
                {
                    formInitContainer.Actions = _applicationUIManager.TranslateHTML(_applicationUIManager.LoadHTML(applicationForm.ActionsHTML));

                    formInitContainer.Actions = _applicationUIManager.AuthorizeActions(formInitContainer.Actions, applicationForm);

                    formInitContainer.Actions = businessEntityFactory.AdjustFormMainActionsToEntityStatus(formInitContainer.Actions, formInitialization.FormCode, baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);

                }

                formInitContainer.FormComponentContainers = new List<FormComponentContainer>();

                foreach (var div in applicationForm.ActiveComponents)
                {
                    formInitContainer.FormComponentContainers.Add(new FormComponentContainer { ApplicationFormComponentId = div.ApplicationFormComponentID, ComponentUniqueID = div.ComponentUniqueID, URL = div.InitializationURL });
                }


            }
        }

        return Ok(formInitContainer);

    }

    [HttpPost(Name = "AuthorizeAction")]
    public IActionResult AuthorizeAction(UIRenderContainer uiRenderContainer)
    {
        string actionEncoder = uiRenderContainer.FormEncoder;
        string callerFormEncoder = uiRenderContainer.CallerFormEncoder;

        //Authenticate the request.
        if (!_applicationUIManager.AuthenticateFormActionRequest(actionEncoder))
        {
            _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;

            return BadRequest(_uIContent);
        }

        string formCode = _applicationUIManager.DecodeFormAction(actionEncoder)[0];
        string formActionCode = _applicationUIManager.DecodeFormAction(actionEncoder)[1];
        string callerFormActionCode = _applicationUIManager.DecodeFormAction(actionEncoder)[2];
        string callerFormCode = string.Empty;

        UserAccount currentUserAccount = _applicationUIManager.CurrentUserAccount;

        if (callerFormActionCode.Split('>').Count() > 1)
        {
            //Imporsontate the form
            string temp = callerFormActionCode;

            callerFormActionCode = temp.Split('>')[1];
            callerFormCode = temp.Split('>')[0];
        }
        else
        {
            callerFormCode = _applicationUIManager.DecodeFormAction(callerFormEncoder)[0];
        }


        //Authorize the request.
        List<string> authorizedFeatures = _applicationUIManager.GetAllAuthorizedFeature(formCode, currentUserAccount.UserAccountID);

        if (authorizedFeatures.IndexOf(formActionCode) == -1)
        {
            _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;

            return BadRequest(_uIContent);
        }


        using (ApplicationFormActionBusinessLogic applicationFormActionBusinessLogic = new ApplicationFormActionBusinessLogic())
        {
            ApplicationFormBusinessLogic applicationFormBusinessLogic = new ApplicationFormBusinessLogic(applicationFormActionBusinessLogic.Context, applicationFormActionBusinessLogic.BusinessValidationResults);

            ApplicationForm applicationForm = applicationFormBusinessLogic.GetByFormCode(callerFormCode, currentUserAccount.UserAccountID);

            if (applicationForm != null)
            {
                ApplicationFormAction applicationFormAction = applicationFormActionBusinessLogic.GetByFromActionCode(callerFormActionCode, applicationForm.ApplicationFormID, currentUserAccount.UserAccountID);

                if (applicationFormAction != null)
                {
                    _uIContent.FormEncoder = actionEncoder;
                    _uIContent.CallbackURL = applicationFormAction.CallBackURL;
                    _uIContent.CallbackFunction = applicationFormAction.CallBackFunction;
                    _uIContent.SuccessCallbackFunction = applicationFormAction.SuccessCallbackFunction;
                    _uIContent.FailureCallbackFunction = applicationFormAction.SuccessCallbackFunction;
                }
            }
        }

        _uIContent.ActionControlId = uiRenderContainer.ActionControlId;

        return Ok(_uIContent);

    }

    private void GenerateQuery()
    {
        Query query = new Query();

        query.BasicQueryStatement = "Select * from dldtabu.area";
        query.Code = "AREAS";
        query.GroupsBy = new List<QueryGroupBy>();

        QueryGroupBy queryGroupBy = new QueryGroupBy();
        queryGroupBy.GroupByStatement = "OFFICE_NAME";
        queryGroupBy.OrderByStatement = "COUNT(*) DESC";
        queryGroupBy.Code = "OFFICE_NAME_GROUP_BY";
        queryGroupBy.SubGroups = new List<QueryGroupBy>();
        QueryGroupBy subQueryGroupBy = new QueryGroupBy();
        subQueryGroupBy.GroupByStatement = "EMPLOYEE_NAME";
        subQueryGroupBy.OrderByStatement = "COUNT(*) DESC";
        subQueryGroupBy.Code = "EMPLOYEE_NAME_GROUP_BY";
        queryGroupBy.SubGroups.Add(subQueryGroupBy);

        query.GroupsBy.Add(queryGroupBy);

        query.Filters = new List<QueryFilter>();
        QueryFilter filter = new QueryFilter();
        filter.FilterStatement = "AREA_ID = 123";
        filter.JoinStatements = new List<string> { "INNER JOIN PROPERTIES PROP ON PROP.PROPERTY_ID = VW.PROPERTY_ID" };
        filter.FilterConfiguration = new QueryFilterConfiguration();
        filter.FilterConfiguration.LookupCode = "AREAS";
        filter.FilterConfiguration.Type = FilterType.Lookup;
        query.Filters.Add(filter);
    }
}
