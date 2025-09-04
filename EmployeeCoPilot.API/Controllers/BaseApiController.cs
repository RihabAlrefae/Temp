using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DTO;
using EmployeeCoPilot.DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.API.Controllers;

public abstract class BaseApiController(ApplicationUIManager applicationUIManager,
    UIContent uIContent,
    CacheService cacheService) : ControllerBase
{
    protected readonly ApplicationUIManager _applicationUIManager = applicationUIManager;
    protected readonly CacheService _cacheService = cacheService;
    protected UIContent _uIContent = uIContent ?? new UIContent();


    // Private backing fields for lazy loading
    private UserAccount? _currentUserAccount;
    private string? _formCode;
    private int? _objectId;

    protected UserAccount CurrentUserAccount
    {
        get
        {
            if (_currentUserAccount == null)
            {
                _currentUserAccount =  _applicationUIManager.CurrentUserAccount;
            }
            return _currentUserAccount!;
        }
    }

    protected string? FormCode
    {
        get
        {
            if (_formCode == null)
            {
                _formCode = HttpContext.Items["FormCode"] as string;
            }
            return _formCode;
        }
    }
    protected int ObjectId
    {
        get
        {
            if (_objectId == null)
            {
                var value = HttpContext.Items["ObjectId"] as string;
                if (!string.IsNullOrEmpty(value))
                    _objectId = int.Parse(value);
                else
                    _objectId = 0;
            }
            return _objectId ?? 0;
        }
    }

    protected void PopulateList(BaseEntityList list, 
        string html,
        UIRenderContainer uiRenderContainer,
        string? paginationAction = null,
        int? totalRecordAccount = null)
    {

        if (list.List != null && list.List.Count > 0)
        {
            list.TotalCount = totalRecordAccount ?? list.List.Count();
            list.CurrentPageIndex = uiRenderContainer.PageIndex;
            list.PageSize = uiRenderContainer.PageSize;  
        }
        else
        {
            list.TotalCount = totalRecordAccount ?? 0;
        }
        if (paginationAction is null)
            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(html, FormCode!, list);
        else
            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(html, FormCode!, list, false, false, paginationAction);

        _uIContent.FormEncoder = uiRenderContainer.FormEncoder!;
        _uIContent.SuccessCallbackFunction = uiRenderContainer.SuccessCallbackFunction!;
        _uIContent.ObjectId = uiRenderContainer.ObjectId!;
    }

    protected ApplicationForm AuthApplicationForm(AppDbContext appDbContext, List<BusinessValidationResult>  businessValidationResults)
    {
        ApplicationFormBusinessLogic applicationFormBusinessLogic = new ApplicationFormBusinessLogic(appDbContext, businessValidationResults);
        var applicationForm = applicationFormBusinessLogic.GetByFormCode(FormCode, CurrentUserAccount.UserAccountID);
        _uIContent.Actions = _applicationUIManager.AuthorizeActions(applicationForm.ActionsHTML, applicationForm);
        return applicationForm;
    }

    protected ApplicationFormComponent FindFormComponentByUniqueCode(AppDbContext appDbContext,
        List<BusinessValidationResult> businessValidationResults,
        string componentUniqueCode)
    {
        var applicationFormBusinessLogic = new ApplicationFormBusinessLogic(appDbContext, businessValidationResults);

        var applicationForm = applicationFormBusinessLogic.GetByFormCode(FormCode, _applicationUIManager.CurrentUserAccount.UserAccountID);

        var applicationFormComponentBusinessLogic = new ApplicationFormComponentBusinessLogic(appDbContext, businessValidationResults);

        var applicationFormComponent = applicationFormComponentBusinessLogic.GetByComponentUniqueID(applicationForm.ApplicationFormID, componentUniqueCode, _applicationUIManager.CurrentUserAccount.UserAccountID);

        return applicationFormComponent;
    }

    protected ApplicationFormComponent GetFormComponnetById(AppDbContext appDbContext,
        List<BusinessValidationResult> businessValidationResults,
        int componentId)
    {
        var applicationFormComponentBusinessLogic = new ApplicationFormComponentBusinessLogic(appDbContext, businessValidationResults);
        var applicationFormComponent = applicationFormComponentBusinessLogic.Get(componentId, _applicationUIManager.CurrentUserAccount.UserAccountID) as ApplicationFormComponent;
        return applicationFormComponent;
    }
    protected List<BusinessValidationResult> TranslateBusinessValidations(List<BusinessValidationResult> validations)
    {
        foreach (var validation in validations)
        {
            if (validation.LocalizedNeeded && !string.IsNullOrEmpty(validation.ValidationCode))
            {
                List<string> formatValues = validation.ArabicDelimetersValues?.Count > 0
                    ? validation.ArabicDelimetersValues
                    : validation.EnglishDelimetersValues ?? new List<string>();

                try
                {
                    string[] resolvedArgs = ResolveLocalizedArgs(formatValues.ToArray(), CurrentUserAccount.Language);

                    validation.ValidationText = _applicationUIManager.GetLabelValue("ErrorsResource",
                        validation.ValidationCode,
                        CurrentUserAccount.Language,
                        resolvedArgs
                    );
                }
                catch(Exception x)
                {
                    validation.ValidationText = validation.ValidationCode;
                }
            }
        }

        return validations;
    }
    private string[] ResolveLocalizedArgs(IEnumerable<string> keys, string language)
    {
        if (keys == null || !keys.Any())
            return Array.Empty<string>(); // or return new[] { "" } if you want one blank arg

        return keys.Select(key =>
        {
          return _applicationUIManager.GetLabelValue("ServiceCatalogueResources", key, language);
           
        }).ToArray();
    }
    protected void PrepareUIContentAfterSuccess(OnSuccessBehaviour successBehaviour,
        BaseBusinessLogic baseBusinessLogic,
        ApplicationForm applicationForm,
        BaseEntity baseEntity,
        string successCallBackFunction,
        string? formObjectId = null)
    { 
        _uIContent.FormEncoder = _applicationUIManager.GenerateFormEncoder(FormCode, baseEntity.GetIdentity().ToString());//set the new form encoder
        _uIContent.ObjectId = formObjectId is null ? _applicationUIManager.EncryptString(baseEntity.GetIdentity().ToString()) : formObjectId;
        _uIContent.BusinessValidations = TranslateBusinessValidations(baseEntity.BusinessValidationResults);
        _uIContent.Actions = baseBusinessLogic.AdjustFormMainActionsToEntityStatus(_uIContent.Actions, FormCode, baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);//readjust the actions

        switch (successBehaviour)
        {
            case OnSuccessBehaviour.RedirectToAction:
                _uIContent.CallbackURL = baseBusinessLogic.BuildURL(applicationForm!.SaveSuccessURL, baseEntity, CurrentUserAccount.UserAccountID);
                break;
            case OnSuccessBehaviour.ExecuteJsFunction:
                _uIContent.SuccessCallbackFunction = successCallBackFunction;
                break;
        }
    }

    protected void PrepareUIContentAfterFailure(BaseBusinessLogic baseBusinessLogic,
        string formEncoder,
        string callBackFunction,
        string? formObjectId = null) {

        _uIContent.FormEncoder = formEncoder; 
        FormInitContainer formInitContainer = new FormInitContainer();
        formInitContainer.ObjectID = (formObjectId == null) ? ObjectId.ToString()! : formObjectId.ToString();
        formInitContainer.FormCode = FormCode!;
        BaseEntity baseEntity = baseBusinessLogic.GetForFormInitialize(formInitContainer, CurrentUserAccount.UserAccountID);//load the initial state of the object
        _uIContent.BusinessValidations = baseEntity != null ? TranslateBusinessValidations(baseEntity.BusinessValidationResults) : _uIContent.BusinessValidations;
        _uIContent.Actions = baseBusinessLogic.AdjustFormMainActionsToEntityStatus(_uIContent.Actions, FormCode!, baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);//readjust the actions
        _uIContent.SuccessCallbackFunction = callBackFunction;

    }

    protected TBusinessSearchCriteria FormatBusinessRequestsSearchCriteris<TBusinessSearchCriteria>(string businessTypeCode,
        string[]? workflowCodes,
        UIRenderContainer uIRenderContainer) where TBusinessSearchCriteria : WorkflowsInstanceListSearchCriteria, new()
    {
        var criteria = new TBusinessSearchCriteria()
        {
            BusinessTypeCode= businessTypeCode,
            WorkflowDefinitionCodes = workflowCodes,
        };
        if (uIRenderContainer.SearchCriterias == null)
        {
            return criteria;
        }
        criteria.InstanceId = GetSearchCriteriaValue<int?>(uIRenderContainer.SearchCriterias, WorkflowInstanceSearchCriterias.INSTANCE_ID);
        criteria.InstanceCreateFromDate = GetSearchCriteriaValue<DateTime?>(uIRenderContainer.SearchCriterias, WorkflowInstanceSearchCriterias.INSTANCE_CREATE_FROM_DATE);
        criteria.InstanceCreateToDate = GetSearchCriteriaValue<DateTime?>(uIRenderContainer.SearchCriterias, WorkflowInstanceSearchCriterias.INSTANCE_CREATE_TO_DATE);
        criteria.SentFromAccountID = GetSearchCriteriaValue<int?>(uIRenderContainer.SearchCriterias, WorkflowInstanceSearchCriterias.SENT_FROM);
        criteria.SendFromDate = GetSearchCriteriaValue<DateTime?>(uIRenderContainer.SearchCriterias, WorkflowInstanceSearchCriterias.SEND_FROM_DATE);
        criteria.SendToDate = GetSearchCriteriaValue<DateTime?>(uIRenderContainer.SearchCriterias, WorkflowInstanceSearchCriterias.SEND_TO_DATE);

        return criteria;
        
    }

    protected TProperty? GetSearchCriteriaValue<TProperty>(List<SearchCriteria> searchCriteriaMap, string key)
    {
        var searchKey = searchCriteriaMap.FirstOrDefault(s => s.Key == key);
        if (searchKey != null)
        {
            // Handle common primitive types specifically for safety and efficiency
            if (typeof(TProperty) == typeof(int) || typeof(TProperty) == typeof(int?))
            {
                if (int.TryParse(searchKey.Value.ToString(), out int intValue))
                {
                    return (TProperty)(object)intValue;
                }
            }
            else if (typeof(TProperty) == typeof(bool) || typeof(TProperty) == typeof(bool?))
            {
                if (bool.TryParse(searchKey.Value.ToString(), out bool boolValue))
                {
                    return (TProperty)(object)boolValue;
                }
            }
            else if (typeof(TProperty) == typeof(DateTime) || typeof(TProperty) == typeof(DateTime?))
            {
                if (DateTime.TryParse(searchKey.Value.ToString(), out DateTime dateTimeValue))
                {
                    return (TProperty)(object)dateTimeValue;
                }
            }
            else if (typeof(TProperty) == typeof(DateOnly) || typeof(TProperty) == typeof(DateOnly?))
            {
                if (DateOnly.TryParse(searchKey.Value.ToString(), out DateOnly dateValue))
                {
                    return (TProperty)(object)dateValue;
                }
            }

            else if (typeof(TProperty) == typeof(string))
            {
                return (TProperty)(object)searchKey.Value.ToString();
            }
            // Add more specific TryParse checks for other types (e.g., decimal, Guid) if needed
            // Fallback for other types
            try
            {
                return (TProperty)Convert.ChangeType(searchKey.Value, Nullable.GetUnderlyingType(typeof(TProperty)) ?? typeof(TProperty));
            }
            catch (Exception ex)
            {
                // Log the error here if necessary. Example:
                // _logger.LogError(ex, "Failed to parse search criteria '{Key}' to type '{Type}'. Raw value: '{RawValue}'", key, typeof(TProperty).Name, rawValue);
            }
        }
        return default(TProperty);
    }

    protected enum OnSuccessBehaviour
    {
        RedirectToAction,
        ExecuteJsFunction
    }

}
