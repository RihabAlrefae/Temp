using EmployeeCoPilot.API.ActionFilters;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.InspectionVisitManagement;
using EmployeeCoPilot.BusinessLogic.ServiceCatalogueRequestsManagement;
using EmployeeCoPilot.DataAccess.DTOs;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;
using EmployeeCopilotEngine;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.API.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class InspectionVisitController : BaseApiController
{
    public InspectionVisitController(ApplicationUIManager applicationUIManager,
        UIContent uIContent,
        CacheService cacheService) : base(applicationUIManager, uIContent, cacheService)
    {
    }

    [HttpPost(Name = "GetInspectionVisitsList")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetInspectionVisitsList(UIRenderContainer uIRenderContainer)
    {
        using (var businessEntityLogic = new InspectionVisitRequestBusinessLogic(_cacheService))
        {
            ApplicationFormComponent applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, "divInspectionVisitsList");

            BaseEntityList InspectionVisitRequests = new BaseEntityList();

            var advanceSearchCriteria = FormatBusinessRequestsSearchCriteris<InspectionVisitRequestsAdvanceSearchCriteria>(BusinesTypeCodes.INSPECTION,
                                                                                                                            null,
                                                                                                                            uIRenderContainer);

            advanceSearchCriteria.PageIndex = uIRenderContainer.PageIndex;
            advanceSearchCriteria.PageSize = uIRenderContainer.PageSize;
            //TODO : Need to assign OwnerUserAccount ID which may be null
            advanceSearchCriteria.CurrentLoggedInUserID = CurrentUserAccount.UserAccountID;

            if (uIRenderContainer.SearchCriterias != null && uIRenderContainer.SearchCriterias.Count > 0)
            {
                var InspectionSiteTypeID = GetSearchCriteriaValue<int?>(uIRenderContainer.SearchCriterias, InspectionVisitSearchCriterias.INSPECTION_SITE_TYPE_ID);
                if (InspectionSiteTypeID.HasValue)
                    advanceSearchCriteria.InspectionSiteTypeID.Add((int)InspectionSiteTypeID);
                advanceSearchCriteria.InspectionSiteID = GetSearchCriteriaValue<int?>(uIRenderContainer.SearchCriterias, InspectionVisitSearchCriterias.INSPECTION_SITE_ID);
                advanceSearchCriteria.InspectionTypeID = GetSearchCriteriaValue<int?>(uIRenderContainer.SearchCriterias, InspectionVisitSearchCriterias.INSPECTION_TYPE_ID);
                advanceSearchCriteria.InspectorUserAccountID = GetSearchCriteriaValue<int?>(uIRenderContainer.SearchCriterias, InspectionVisitSearchCriterias.INSPECTOR_USER_ACCOUNT_ID);
                advanceSearchCriteria.ScheduledDateFrom = GetSearchCriteriaValue<DateTime?>(uIRenderContainer.SearchCriterias, InspectionVisitSearchCriterias.SCHEDULED_DATE_FROM);
                advanceSearchCriteria.ScheduledDateTo = GetSearchCriteriaValue<DateTime?>(uIRenderContainer.SearchCriterias, InspectionVisitSearchCriterias.SCHEDULED_DATE_TO);
                InspectionVisitRequests.SearchText = advanceSearchCriteria.SearchText = GetSearchCriteriaValue<string?>(uIRenderContainer.SearchCriterias, InspectionVisitSearchCriterias.SEARCH_TEXT);
            }

            int totalRecordsCount = 0;

            InspectionVisitRequests.List = businessEntityLogic.GetCompletedInspectionVisitRequestsList(advanceSearchCriteria, out totalRecordsCount);
      

            PopulateList(InspectionVisitRequests,
                         _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML!),
                         uIRenderContainer,
                         "INSPECTION_VISIT_PAGINATION",
                         totalRecordsCount);

            return Ok(_uIContent);
        }
    }


    [HttpPost(Name = "GetInspectionVisit")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetInspectionVisit(UIRenderContainer uiRenderContainer)
    {
        using (var businessEntityLogic = new InspectionVisitBusinessLogic(_cacheService))
        { 
            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
            var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId);

            var   inspectionVisit = businessEntityLogic.InitializeNewEntity(_applicationUIManager.CurrentUserAccount.UserAccountID, null) as VW_INSPECTION_VISIT;

            var inspectionConfiguration = businessEntityLogic.GetInspectionBusinessConfiguration();
            inspectionVisit!.ConfiguredVisitPeriod = inspectionConfiguration.VisitPeriod;

            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), _applicationUIManager.GetDecodedFormCode(uiRenderContainer.FormEncoder), inspectionVisit);

            return Ok(_uIContent);
        }

    }


    [HttpPost(Name = "GetInspectionSiteTypes")]
    public IActionResult GetInspectionSiteTypes(UIRenderContainer uIRenderContainer)
    {
        using (var businessEntityLogic = new InspectionVisitBusinessLogic(_cacheService))
        {
            var lookupManager = new LookupManager(_cacheService);

            var inspectionSiteTypesList = new BaseEntityList();

            var inspectionSiteTypesListItems = lookupManager.GetAllByLookupCode(CachedConstants.INSPECTION_SITE_TYPE);

            var userType = businessEntityLogic.GetUserType(CurrentUserAccount.UserAccountID);
            if (userType == null)
            {
                // user not in inspection module at all
                return Ok(_uIContent);
            }

            List<int> inspectionSiteTypeResponsibleForIds = new(); 
            if(userType == InspectionUserType.INSPECTOR)
            {
                inspectionSiteTypeResponsibleForIds = businessEntityLogic.GetInspectionSiteTypeUserResponsibleFor(CurrentUserAccount.UserAccountID);
                // filter only inspection site type that user responsible for
                inspectionSiteTypesListItems = inspectionSiteTypesListItems.Where(item => int.TryParse(item.Value, out int inspectionSiteTypeID) && inspectionSiteTypeResponsibleForIds.Contains(inspectionSiteTypeID)).ToList();
            }

            string? searchText = string.Empty;
            if (uIRenderContainer.SearchCriterias != null)
            {
                searchText = GetSearchCriteriaValue<string>(uIRenderContainer.SearchCriterias, InspectionVisitSearchCriteriasForDropDown.SERACH_TEXT);
            }

            inspectionSiteTypesList.List = lookupManager.FilterCachedLookup(inspectionSiteTypesListItems, searchText, null, null);

            string autoCompleteHTML = _applicationUIManager.LoadHTML("\\InspectionVisits\\InspectionSiteTypesList.html");

            PopulateList(inspectionSiteTypesList,
                autoCompleteHTML,
                uIRenderContainer);

            return Ok(_uIContent);
        }
       
    }

    [HttpPost(Name = "GetInspectionSites")]
    public IActionResult GetInspectionSites(UIRenderContainer uIRenderContainer)
    {
        var businessEntityLogic = new LookupManager(_cacheService);

        var inspectionSiteTypesList = new BaseEntityList();


        var lookupCode = CachedConstants.INSPECTION_SITE;
        string? searchText = string.Empty;
        string? inspectionSiteTypeId = "0";
        if (uIRenderContainer.SearchCriterias != null && uIRenderContainer.SearchCriterias.Count > 0)
        {
            var newSiteChecked = GetSearchCriteriaValue<bool>(uIRenderContainer.SearchCriterias, InspectionVisitSearchCriteriasForDropDown.NEW_SITE_CHECKED);
            if (newSiteChecked)
                lookupCode = CachedConstants.NEW_INSPECTION_SITE;
            searchText = GetSearchCriteriaValue<string>(uIRenderContainer.SearchCriterias, InspectionVisitSearchCriteriasForDropDown.SERACH_TEXT);
            inspectionSiteTypeId = GetSearchCriteriaValue<string>(uIRenderContainer.SearchCriterias, InspectionVisitSearchCriteriasForDropDown.INSPECTION_SITE_TYPE_ID);
        }
        var inspectionSitesListItems = businessEntityLogic.GetAllByLookupCode(lookupCode);

        inspectionSiteTypesList.List = businessEntityLogic.FilterCachedLookup(inspectionSitesListItems, searchText, null, inspectionSiteTypeId);


        string autoCompleteHTML = _applicationUIManager.LoadHTML("\\InspectionVisits\\InspectionSitesList.html");

        PopulateList(inspectionSiteTypesList,
            autoCompleteHTML,
            uIRenderContainer);

        return Ok(_uIContent);
    }


    [HttpPost(Name = "GetInspectionTypes")]
    public IActionResult GetInspectionTypes(UIRenderContainer uIRenderContainer)
    {
        var businessEntityLogic = new LookupManager(_cacheService);

        var inspectionSiteTypesList = new BaseEntityList();

        var lookupCode = CachedConstants.INSPECTION_TYPE;
        string? searchText = string.Empty;
        string? inspectionSiteTypeId = "0";
        if (uIRenderContainer.SearchCriterias != null && uIRenderContainer.SearchCriterias.Count > 0)
        {
            var newSiteChecked = GetSearchCriteriaValue<bool>(uIRenderContainer.SearchCriterias, InspectionVisitSearchCriteriasForDropDown.NEW_SITE_CHECKED);
            if (newSiteChecked)
                lookupCode = CachedConstants.INSPECTION_TYPE_FOR_NEW_SITE;
            searchText = GetSearchCriteriaValue<string>(uIRenderContainer.SearchCriterias, InspectionVisitSearchCriteriasForDropDown.SERACH_TEXT);
            inspectionSiteTypeId = GetSearchCriteriaValue<string>(uIRenderContainer.SearchCriterias, InspectionVisitSearchCriteriasForDropDown.INSPECTION_SITE_TYPE_ID);
        }

        var inspectionTypesListItems = businessEntityLogic.GetAllByLookupCode(lookupCode);
        
        

        inspectionSiteTypesList.List = businessEntityLogic.FilterCachedLookup(inspectionTypesListItems, searchText, null, inspectionSiteTypeId);

        string autoCompleteHTML = _applicationUIManager.LoadHTML("\\InspectionVisits\\InspectionTypesList.html");

        PopulateList(inspectionSiteTypesList,
            autoCompleteHTML,
            uIRenderContainer);

        return Ok(_uIContent);
    }

    [HttpPost(Name = "GetUserInInspectionModule")]
    public IActionResult GetUserInInspectionModule(UIRenderContainer uIRenderContainer)
    {
        using (var businessEntityLogic = new InspectionVisitBusinessLogic(_cacheService))
        {
            var userType = businessEntityLogic.GetUserType(CurrentUserAccount.UserAccountID);
            if (userType == null)
            {
                // user not in inspection module at all
                return Ok(_uIContent);
            }

            string? searchText = string.Empty;
            string? inspectionSiteTypeId = "0";
            if (uIRenderContainer.SearchCriterias != null && uIRenderContainer.SearchCriterias.Count > 0)
            {
                searchText = GetSearchCriteriaValue<string>(uIRenderContainer.SearchCriterias, InspectionVisitSearchCriteriasForDropDown.SERACH_TEXT);
                inspectionSiteTypeId = GetSearchCriteriaValue<string>(uIRenderContainer.SearchCriterias, InspectionVisitSearchCriteriasForDropDown.INSPECTION_SITE_TYPE_ID);
            }

            var inspectionSiteTypeUserAccountIDs =  businessEntityLogic.GetInspectionSiteTypeUsers(int.Parse(inspectionSiteTypeId!));


            if (userType == InspectionUserType.INSPECTOR)
            {
                // filter only inspection site type that user responsible for
                inspectionSiteTypeUserAccountIDs = inspectionSiteTypeUserAccountIDs.Where(u => u == CurrentUserAccount.UserAccountID).ToList();
            }

            var userBusinessLogic = new UserAccountBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
            var usersInInspection = new List<LookupContainer>();
            foreach (var userId in inspectionSiteTypeUserAccountIDs)
            {
                var userAccount = userBusinessLogic.Get(userId, CurrentUserAccount.UserAccountID) as UserAccount;
                if(userAccount != null && userAccount.IsActive) 
                    usersInInspection.Add(new LookupContainer() { Value = userId.ToString(), Text = userAccount!.Name });
            }

            var lookupManager = new LookupManager(_cacheService);
            var usersInInspectionList = new BaseEntityList();
            usersInInspectionList.List = lookupManager.FilterCachedLookup(usersInInspection, searchText, null, null);

            string autoCompleteHTML = _applicationUIManager.LoadHTML("\\UserAccountHTML\\UserFullNamesList.html");

            PopulateList(usersInInspectionList,
                autoCompleteHTML,
                uIRenderContainer);

            return Ok(_uIContent);
        }

    }



    [HttpPost(Name = "SaveInspectionVisit")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult SaveInspectionVisit(FormContent formContent)
    {
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        using (var businessEntityLogic = new InspectionVisitBusinessLogic(_cacheService))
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
                                                                       ObjectsContants.INSPECTION_VISIT_EDIT,
                                                                       ObjectId.ToString(),
                                                                       CurrentUserAccount!.UserAccountID);


            baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);

            PrepareUIContentAfterSuccess(OnSuccessBehaviour.RedirectToAction,
                businessEntityLogic,
                appForm,
                baseEntity, 
                formContent.SuccessCallbackFunction!);

            return Ok(_uIContent);

        }

    }

}
