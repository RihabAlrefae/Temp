using EmployeeCoPilot.API.ActionFilters;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.ServiceCatalogueManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.ServiceCatalogue;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.API.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class ServiceCatalogueController : BaseApiController
{

    private readonly HttpClient _httpClient;

    public ServiceCatalogueController(ApplicationUIManager applicationUIManager,
     UIContent uIContent,
     CacheService cacheService,
     IHttpClientFactory httpClientFactory) : base(applicationUIManager, uIContent, cacheService)
    {
        _httpClient = httpClientFactory.CreateClient(); 
    }


    [HttpPost(Name = "GetServiceCatalogueItem")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetServiceCatalogueItem(UIRenderContainer uiRenderContainer)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.SERVICE_CARD_EDIT, null, null) as ServiceCatalogueItemBusinessLogic)
        {
            var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId);

            VW_SERVICE_CATALOGUE_ITEM serviceCatalogueItem = businessEntityLogic.GetFullBasicDetails(ObjectId, _applicationUIManager.CurrentUserAccount.UserAccountID) as VW_SERVICE_CATALOGUE_ITEM;

            if (serviceCatalogueItem == null)
            {
                Dictionary<string, object> additionalData = new Dictionary<string, object>();

                additionalData.Add("OperationType", "Fetch");
                serviceCatalogueItem = businessEntityLogic.InitializeNewEntity(_applicationUIManager.CurrentUserAccount.UserAccountID, additionalData) as VW_SERVICE_CATALOGUE_ITEM;
            }

            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML),
                _applicationUIManager.GetDecodedFormCode(uiRenderContainer.FormEncoder),
                serviceCatalogueItem,
                false,
                false,
                null,
                businessEntityLogic);

            return Ok(_uIContent);
        }

    }

    [HttpPost(Name = "FilterBusinessOwners")]
    public IActionResult FilterBusinessOwners(FormContent formContent)
    {
        _uIContent.FormEncoder = formContent.FormEncoder;

        string formCode = _applicationUIManager.DecodeFormEncode(formContent.FormEncoder)[0];
        int businessRequirementsId = _applicationUIManager.GetDecodedObjectId(formContent.FormEncoder);

        List<LookupContainer> departmentsList = new LookupManager(_cacheService).GetAllByLookupCode(CacheServiceHelper.CachedConstants.BUSINESS_OWNERS);
        UserInSystemRoleBusinessLogic userInSystemRoleBusinessLogic = new UserInSystemRoleBusinessLogic();

        List<BaseEntity> userRoles = userInSystemRoleBusinessLogic.GetRolesByUserAccountId(CurrentUserAccount.GetIdentity(), CurrentUserAccount.GetIdentity());

        if (CurrentUserAccount.DepartmentID != null && !userInSystemRoleBusinessLogic.UserHasRole(userRoles, ServiceCardWorkflowDefinitionStarterCodes.SERVICE_PIONEER, CurrentUserAccount.GetIdentity()))
        {

            departmentsList = departmentsList.Where(s => s.Code == CurrentUserAccount.DepartmentID.ToString()).ToList();
        }

        string autoCompleteHTML = _applicationUIManager.LoadHTML("\\ServiceCatalogue\\SectionsList.html");

        string searchText = string.Empty;

        if (formContent.SearchCriterias != null)
        {
            if (formContent.SearchCriterias.FirstOrDefault(c => c.Key == OrgChartSearchCriterias.SERACH_TEXT) != null)
            {
                searchText = formContent.SearchCriterias.FirstOrDefault(c => c.Key == OrgChartSearchCriterias.SERACH_TEXT).Value.ToString().ToLower();
            }
        }

        foreach (LookupContainer sector in departmentsList)
        {
            if (string.IsNullOrWhiteSpace(searchText) ||
                sector.Text.ToLower().IndexOf(searchText) != -1)
            {
                _uIContent.HTML += _applicationUIManager.PopulateHTMLData(autoCompleteHTML, formCode, sector);
            }
        }

        _uIContent.SuccessCallbackFunction = formContent.SuccessCallbackFunction;

        return Ok(_uIContent);


    }

    [HttpPost(Name = "GetServiceCardDetails")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetServiceCardDetails(UIRenderContainer uiRenderContainer)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.SERVICE_CATALOGUE_ITEM_DETAIL, null, null) as ServiceDetailBusinessLogic)
        {
            var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId);

            var t = _applicationUIManager.DecodeFormEncode(uiRenderContainer.FormEncoder);

            var callerFormActionCode = _applicationUIManager.DecryptString(uiRenderContainer.FormEncoder);
            int serviceCatalogueItemId = _applicationUIManager.GetDecodedObjectId(uiRenderContainer.FormEncoder);

            BaseEntityList serviceDetails = new BaseEntityList();

            serviceDetails.List = businessEntityLogic.GetAllByServiceItemIDAndDetailCode(serviceCatalogueItemId, applicationFormComponent.InitializationParameters, _applicationUIManager.CurrentUserAccount.UserAccountID);

            string loadedHtml = _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML);
            string EditHTML = loadedHtml.Replace("[THE_LOOKUP_VALUE]", applicationFormComponent.InitializationParameters);
            EditHTML = EditHTML.Replace("[COMPONENT_UNIQUE_CODE]", applicationFormComponent.ComponentUniqueID);

            PopulateList(serviceDetails, EditHTML, uiRenderContainer);
        }

        return Ok(_uIContent);
    }

    [HttpPost(Name = "RefreshServiceCardDetails")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult RefreshServiceCardDetails(UIRenderContainer uiRenderContainer)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.SERVICE_CATALOGUE_ITEM_DETAIL, null, null) as ServiceDetailBusinessLogic)
        {
            var applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ObjectId);

            BaseEntityList serviceDetailsList = new BaseEntityList();
            serviceDetailsList.List = businessEntityLogic.GetAllByServiceItemIDAndDetailCode(ObjectId, applicationFormComponent.InitializationParameters, _applicationUIManager.CurrentUserAccount.UserAccountID);

            string loadedHtml = _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML);
            string EditHTML = loadedHtml.Replace("[THE_LOOKUP_VALUE]", applicationFormComponent.InitializationParameters);
            EditHTML = EditHTML.Replace("[COMPONENT_UNIQUE_CODE]", applicationFormComponent.ComponentUniqueID);

            PopulateList(serviceDetailsList, EditHTML, uiRenderContainer);
        }
        return Ok(_uIContent);
    }

    [HttpPost(Name = "GetServiceCatalogueItemsList")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetServiceCatalogueItemsList(UIRenderContainer uiRenderContainer)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactoryEngine.GetBusinessEntityFactory(CacheServiceHelper.ObjectsContants.SERVICE_CATALOGUE_LIST, null, null) as ServiceCatalogueItemBusinessLogic)
        {
            var applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, "divServiceCatalogueItemsList");

            BaseEntityList serviceCatalogueItems = new BaseEntityList();

            var serviceCatalogueItemsListSearchCriteria = new ServiceCatalogueItemsListAdvanceSearchCriteria()
            {
                ShowActiveServices = true,
                OnlyLastVersion = true,
                PageIndex = uiRenderContainer.PageIndex,
                PageSize = uiRenderContainer.PageSize == 0 ? 10 : uiRenderContainer.PageSize
            };
            serviceCatalogueItemsListSearchCriteria.OwnerUserAccountID = _applicationUIManager.CurrentUserAccount.UserAccountID;

            if (uiRenderContainer.SearchCriterias != null)
            {
                if (uiRenderContainer.SearchCriterias.FirstOrDefault(c => c.Key == ServiceCatalogueSearchCriterias.SERACH_TEXT) != null)
                {
                    serviceCatalogueItems.SearchText = serviceCatalogueItemsListSearchCriteria.SearchText = uiRenderContainer.SearchCriterias.FirstOrDefault(c => c.Key == ServiceCatalogueSearchCriterias.SERACH_TEXT).Value.ToString();
                }
            }
            int totalRecordsCount = 0;
            serviceCatalogueItems.List = businessEntityLogic.GetServiceCatalogueItemsList(serviceCatalogueItemsListSearchCriteria, out totalRecordsCount, _applicationUIManager.CurrentUserAccount.UserAccountID);

            if (serviceCatalogueItems.List != null)
                serviceCatalogueItems.TotalCount = totalRecordsCount;

            PopulateList(serviceCatalogueItems,
                _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML),
                uiRenderContainer,
                "SERVICE_CATALOGUE_ITEM_PAGINATION",
                 totalRecordsCount);

        }

        return Ok(_uIContent);
    }

    [HttpPost(Name = "SaveServiceCatalogueItem")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult SaveServiceCatalogueItem(FormContent formContent)
    {
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        //string serviceCatalogueItemId = _applicationUIManager.DecryptString(formContent.ObjectId);

        using (var businessEntityLogic = new ServiceCatalogueItemBusinessLogic(_cacheService))
        {
            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            if (_uIContent.ControlsValidations.Count != 0)
            {
                PrepareUIContentAfterFailure(businessEntityLogic,
                    formContent.FormEncoder,
                    formContent.SuccessCallbackFunction!);
                return Ok(_uIContent);
            }


            //Convert to Recap Model.
            BaseEntity baseEntity = businessEntityLogic.ConvertToModel(formContent,
                                                                       ObjectsContants.SERVICE_CARD_EDIT,
                                                                       /*ObjectId==0 ? serviceCatalogueItemId :*/ ObjectId.ToString(),
                                                                       CurrentUserAccount!.UserAccountID);


            baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);

            PrepareUIContentAfterSuccess(OnSuccessBehaviour.RedirectToAction, businessEntityLogic, appForm, baseEntity, formContent.SuccessCallbackFunction!);
            return Ok(_uIContent);

        }

    }

    [HttpPost(Name = "ModifyServiceCatalogueItem")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult ModifyServiceCatalogueItem(FormContent formContent)
    {
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        string serviceCatalogueItemId = _applicationUIManager.DecryptString(formContent.ObjectId);

        using (var businessEntityLogic = new ServiceCatalogueItemBusinessLogic(_cacheService))
        {
            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);



            //Convert to Recap Model.
            formContent.AdditionalData = serviceCatalogueItemId;
            BaseEntity baseEntity = businessEntityLogic.ConvertToModel(formContent,
                                                                       ObjectsContants.SERVICE_CARD_EDIT,
                                                                       /*ObjectId==0 ? serviceCatalogueItemId :*/ ObjectId.ToString(),
                                                                       CurrentUserAccount!.UserAccountID);


            baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);

            PrepareUIContentAfterSuccess(OnSuccessBehaviour.RedirectToAction, businessEntityLogic, appForm, baseEntity, formContent.SuccessCallbackFunction!);
            return Ok(_uIContent);

        }

    }

    [HttpPost(Name = "SaveServiceDetail")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult SaveServiceDetail(FormContent formContent)
    {
        string serviceDetailsId = _applicationUIManager.DecryptString(formContent.ObjectId);

        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        //Initialize the business entity factor
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactoryEngine.GetBusinessEntityFactory(ObjectsContants.SERVICE_CATALOGUE_ITEM_DETAIL, null, null) as BaseBusinessLogic)
        {
            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
            var applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, formContent.ComponentContents.FirstOrDefault().ComponentUnqiueId);

            if (_uIContent.ControlsValidations.Count != 0)
            {
                PrepareUIContentAfterFailure(businessEntityLogic,
                    formContent.FormEncoder,
                    formContent.SuccessCallbackFunction!);
                return Ok(_uIContent);
            }

            string detailType = applicationFormComponent.InitializationParameters;
            formContent.AdditionalData = detailType;

            //Convert to Recap Model.
            BaseEntity baseEntity = businessEntityLogic.ConvertToModel(formContent,
                                                                       ObjectsContants.SERVICE_CATALOGUE_ITEM_DETAIL,
                                                                       serviceDetailsId.ToString(), CurrentUserAccount.UserAccountID);

            //Do Business.
            if (baseEntity.IsNew)
            {
                ((ServiceDetail)baseEntity).ServiceCatalogueItemID = ObjectId;
            }

            ((ServiceDetail)baseEntity).DetailTypeCode = detailType;
            baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);


            PrepareUIContentAfterSuccess(OnSuccessBehaviour.RedirectToAction, businessEntityLogic, appForm, baseEntity, formContent.SuccessCallbackFunction!);
            // Override Object Id and Set 
            _uIContent.ApplicationFormComponentId = applicationFormComponent.ApplicationFormComponentID;
            _uIContent.ObjectId = applicationFormComponent.ComponentUniqueID;
        }

        return Ok(_uIContent);

    }


    [HttpPost(Name = "DeleteServiceDetail")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult DeleteServiceDetail(FormContent formContent)
    {

        int serviceDetailsId = int.Parse(_applicationUIManager.DecryptString(formContent.ObjectId));

        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactoryEngine.GetBusinessEntityFactory(ObjectsContants.SERVICE_CATALOGUE_ITEM_DETAIL, null, null) as BaseBusinessLogic)
        {
            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            BaseEntity baseEntity = businessEntityLogic.Get(serviceDetailsId, _applicationUIManager.CurrentUserAccount.UserAccountID);

            if (baseEntity == null)
            {
                PrepareUIContentAfterFailure(businessEntityLogic,
                    formContent.FormEncoder,
                    formContent.SuccessCallbackFunction!);
                return Ok(_uIContent);
            }

            baseEntity.BusinessValidationResults = businessEntityLogic.Delete(baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);

            PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction, businessEntityLogic, appForm, baseEntity, formContent.SuccessCallbackFunction!, formContent.ComponentContents.FirstOrDefault().ComponentUnqiueId);

            return Ok(_uIContent);

        }
    }

    [HttpPost(Name = "GetServiceInternalRelations")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetServiceInternalRelations(UIRenderContainer uiRenderContainer)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactoryEngine.GetBusinessEntityFactory(ObjectsContants.SERVICE_CATALOGUE_ITEM_RELATION, null, null) as ServiceRelationBusinessLogic)
        {
            var applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, "divServiceInternalRelations");

            BaseEntityList serviceInternalRelations = new BaseEntityList();

            serviceInternalRelations.List = businessEntityLogic.GetAllByServiceItemID(ObjectId, _applicationUIManager.CurrentUserAccount.UserAccountID);

            PopulateList(serviceInternalRelations, _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), uiRenderContainer);
        }

        return Ok(_uIContent);
    }

    [HttpPost(Name = "SaveServiceInternalRelation")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult SaveServiceInternalRelation(FormContent formContent)
    {
        string serviceInternalRelationId = _applicationUIManager.DecryptString(formContent.ObjectId);

        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        BusinessEntitiesFactoryEngine businessEntitiesFactory = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactory.GetBusinessEntityFactory(ObjectsContants.SERVICE_CATALOGUE_ITEM_RELATION, null, null) as BaseBusinessLogic)
        {
            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            if (_uIContent.ControlsValidations.Count != 0)
            {
                PrepareUIContentAfterFailure(businessEntityLogic,
                    formContent.FormEncoder,
                    formContent.SuccessCallbackFunction!,
                    serviceInternalRelationId);

                return Ok(_uIContent);
            }

            //Convert to Recap Model.
            BaseEntity baseEntity = businessEntityLogic.ConvertToModel(formContent,
                                                                        ObjectsContants.SERVICE_CATALOGUE_ITEM_RELATION,
                                                                        serviceInternalRelationId.ToString(),
                                                                        CurrentUserAccount.UserAccountID);

            //Do Business.
            if (baseEntity.IsNew)
            {
                ((ServiceRelation)baseEntity).ServiceCatalogueItemID = ObjectId;
            }

            baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);

            PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction, businessEntityLogic, appForm, baseEntity, formContent.SuccessCallbackFunction!);
            return Ok(_uIContent);

        }

    }

    [HttpPost(Name = "DeleteServiceInternalRelation")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult DeleteServiceInternalRelation(FormContent formContent)
    {

        string serviceInternalRelationId = _applicationUIManager.DecryptString(formContent.ObjectId);


        BusinessEntitiesFactoryEngine businessEntitiesFactory = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactory.GetBusinessEntityFactory(ObjectsContants.SERVICE_CATALOGUE_ITEM_RELATION, null, null) as BaseBusinessLogic)
        {

            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            BaseEntity baseEntity = businessEntityLogic.Get(int.Parse(serviceInternalRelationId), _applicationUIManager.CurrentUserAccount.UserAccountID);

            if (baseEntity == null)
            {
                PrepareUIContentAfterFailure(businessEntityLogic,
                    formContent.FormEncoder,
                    formContent.SuccessCallbackFunction!,
                    serviceInternalRelationId);
                return Ok(_uIContent);
            }

            baseEntity.BusinessValidationResults = businessEntityLogic.Delete(baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);

            PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction, businessEntityLogic, appForm, baseEntity, formContent.SuccessCallbackFunction!);

            return Ok(_uIContent);
        }


    }

    [HttpPost(Name = "GetServiceCatalogueItemsListFilterPage")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetServiceCatalogueItemsListFilterPage(UIRenderContainer uIRenderContainer)
    {
        using (var businessEntityLogic = new ServiceCatalogueItemBusinessLogic(_cacheService))
        {
            var applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, "divServiceCatalogueItemsList");

            BaseEntityList serviceCatalogueItems = new BaseEntityList();

            var serviceCatalogueItemsListAdvanceSearchCriteria = new ServiceCatalogueItemsListAdvanceSearchCriteria()
            {
                ShowActiveServices = true,
                PageIndex = uIRenderContainer.PageIndex,
                PageSize = uIRenderContainer.PageSize
            };


            if (uIRenderContainer.SearchCriterias != null)
            {
                serviceCatalogueItemsListAdvanceSearchCriteria.BaseServiceId = GetSearchCriteriaValue<int?>(uIRenderContainer.SearchCriterias, ServiceCatalogueSearchCriterias.BASE_SERVICE);
                serviceCatalogueItemsListAdvanceSearchCriteria.BusinessOwnerId = GetSearchCriteriaValue<int?>(uIRenderContainer.SearchCriterias, ServiceCatalogueSearchCriterias.BUSINESS_OWNER);
                serviceCatalogueItemsListAdvanceSearchCriteria.PackageId = GetSearchCriteriaValue<int?>(uIRenderContainer.SearchCriterias, ServiceCatalogueSearchCriterias.PACKAGE);
                serviceCatalogueItemsListAdvanceSearchCriteria.ServiceTypeId = GetSearchCriteriaValue<int?>(uIRenderContainer.SearchCriterias, ServiceCatalogueSearchCriterias.SERVICE_TYPE);
                serviceCatalogueItemsListAdvanceSearchCriteria.ServiceClassificationId = GetSearchCriteriaValue<int?>(uIRenderContainer.SearchCriterias, ServiceCatalogueSearchCriterias.SERVICE_CLASSIFICATION);

                // For OnlyLastVersion, get nullable bool and provide default if null
                serviceCatalogueItemsListAdvanceSearchCriteria.OnlyLastVersion = GetSearchCriteriaValue<bool?>(uIRenderContainer.SearchCriterias, ServiceCatalogueSearchCriterias.ONLY_LASTVERSION) ?? true;

                // For string properties
                serviceCatalogueItemsListAdvanceSearchCriteria.ServiceName = GetSearchCriteriaValue<string>(uIRenderContainer.SearchCriterias, ServiceCatalogueSearchCriterias.SERVICE_NAME);
                serviceCatalogueItemsListAdvanceSearchCriteria.ServiceCode = GetSearchCriteriaValue<string>(uIRenderContainer.SearchCriterias, ServiceCatalogueSearchCriterias.SERVICE_CODE);


            }

            int totalRecordsCount = 0;
            serviceCatalogueItems.List = businessEntityLogic.GetServiceCatalogueItemsList(serviceCatalogueItemsListAdvanceSearchCriteria, out totalRecordsCount, _applicationUIManager.CurrentUserAccount.UserAccountID);


            PopulateList(serviceCatalogueItems,
                         _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML),
                         uIRenderContainer,
                         "SERVICE_CATALOGUE_ITEM_PAGINATION",
                         totalRecordsCount);

            return Ok(_uIContent);
        }



    }


    [HttpPost(Name = "TranslateContent")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public async Task<IActionResult> TranslateContent(FormContent formContent)
    {

        var propertyToTranlate = formContent.ComponentContents.FirstOrDefault()!
                                                     .ControlContents.FirstOrDefault()!.PropertyName!;
        var arabicContent = formContent.ComponentContents.FirstOrDefault()!
                                                         .ControlContents.FirstOrDefault()!.Content;

        // do translation

        _uIContent.BusinessObject = new
        {
            TranslateContent = await TranslateText(arabicContent, "en", "ar")
    };

        _uIContent.FormEncoder = formContent.FormEncoder;
        _uIContent.SuccessCallbackFunction = formContent.SuccessCallbackFunction!;
        _uIContent.ActionControlId = formContent.ActionControlId!;

        return Ok(_uIContent);

    }
    private async Task<string> TranslateText(string textToTranslate, string targetLanguageCode, string sourceLanguageCode = null)
    {
        var payload = new
        {
            q = textToTranslate,
            source = sourceLanguageCode ?? "auto", // default to auto-detect
            target = targetLanguageCode,
            format = "text"
        };

        var json = JsonConvert.SerializeObject(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var url = $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(textToTranslate)}&langpair=ar|en";
        var response = await _httpClient.GetStringAsync(url);

        try
        {
            dynamic result = JsonConvert.DeserializeObject(response);
            string re = result.responseData.translatedText;
            return re;
        }
        catch
        {
            // log the raw result here for debugging
            return $"Unexpected response";
        }
    }

}

