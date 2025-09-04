using EmployeeCoPilot.API.ActionFilters;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.InspectionVisitManagement;
using EmployeeCoPilot.BusinessLogic.ServiceCatalogueRequestsManagement;
using EmployeeCoPilot.BusinessLogic.SupportingDocumentManagement;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement.Engine;
using EmployeeCoPilot.DataAccess.DTO;
using EmployeeCoPilot.DataAccess.DTOs;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;
using EmployeeCoPilot.DataAccess.Models.SupportingDocuments;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.IdentityModel.Tokens;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.API.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class InspectionVisitRequestsController : BaseApiController
{
    public InspectionVisitRequestsController(ApplicationUIManager applicationUIManager,
        UIContent uIContent,
        CacheService cacheService) : base(applicationUIManager, uIContent, cacheService)
    {
    }

    // const
    private const string scheduledInspectionVisitRequestsListComponentId = "divScheduledInspectionVisitRequestsList";
    private const string scheduledInspectionVisitRequestsListPaginationActionCode = "SCHEDLUED_INSPECTION_VISIT_REQUESTS_LIST";

    private const string onGoingInspectionVisitRequestsListComponentId = "divOnGoingInspectionVisitRequestsList";
    private const string onGoingInspectionVisitRequestsListPaginationActionCode = "ONGOLING_INSPECTION_VISIT_REQUESTS_LIST";

    [HttpPost(Name = "GetScheduledInspectionVisitRequestsList")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public async Task<IActionResult> GetScheduledInspectionVisitRequestsList(UIRenderContainer uiRenderContainer)
    {
        return await GetInspectionVisitRequestsList(uiRenderContainer,
            scheduledInspectionVisitRequestsListComponentId,
            scheduledInspectionVisitRequestsListPaginationActionCode);
    }

    [HttpPost(Name = "GetOnGoingInspectionVisitRequestsList")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public async Task<IActionResult> GetOnGoingInspectionVisitRequestsList(UIRenderContainer uiRenderContainer)
    {
        return await GetInspectionVisitRequestsList(uiRenderContainer,
           onGoingInspectionVisitRequestsListComponentId,
           onGoingInspectionVisitRequestsListPaginationActionCode);
    }


    private async Task<IActionResult> GetInspectionVisitRequestsList(UIRenderContainer uIRenderContainer,
                                                                         string applicationFormComponentId,
                                                                         string paginationActionCode)
    {

        using (var businessEntityLogic = new InspectionVisitRequestBusinessLogic(_cacheService))
        {
            ApplicationFormComponent applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, applicationFormComponentId);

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

            switch (applicationFormComponentId)
            {
                case scheduledInspectionVisitRequestsListComponentId:
                    InspectionVisitRequests.List = businessEntityLogic.GetScheduledInspectionVisitRequestsList(advanceSearchCriteria, out totalRecordsCount);
                    break;
                case onGoingInspectionVisitRequestsListComponentId:
                    InspectionVisitRequests.List = businessEntityLogic.GetOnGoingInspectionVisitRequestsList(advanceSearchCriteria, out totalRecordsCount);
                    break;
                default:
                    InspectionVisitRequests.List = new List<BaseEntity>();
                    break;
            }

            PopulateList(InspectionVisitRequests,
                         _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML),
                         uIRenderContainer,
                         paginationActionCode,
                         totalRecordsCount);

            return Ok(_uIContent);
        }

    }

    [HttpPost(Name = "GetInspectionVisitByInstance")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetInspectionVisitByInstance(UIRenderContainer uiRenderContainer)
    {
        using (var businessEntityLogic = new InspectionVisitBusinessLogic(_cacheService))
        {
            var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId);
            var workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);
            var securityCheck = InspectionVisitSecurityCheck(businessEntityLogic, workflowEngine);

            if(!securityCheck.Item1)
            {
            
                switch (securityCheck.Item2)
                {
                    case 401:
                        _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;
                        return Ok(_uIContent);
                    case 404:
                        _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_FOUND;
                        return Ok(_uIContent);
                    case 409:
                        break; // It is completed or terminated terminated ..
                }
            
            }

            var inspectionVisit = securityCheck.Item4;
            inspectionVisit!.LastStepCode = workflowEngine.GetLastStep(ObjectId, CurrentUserAccount.UserAccountID).StepCode;
            
            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), 
                                                                     FormCode,
                                                                     inspectionVisit);

            return Ok(_uIContent);
        }

    }

    [HttpPost(Name = "ExportCompletedInspectionVisitPDFReport")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult ExportCompletedInspectionVisitPDFReport(FormContent formContent)
    {
        using (var businessEntityLogic = new InspectionVisitBusinessLogic(_cacheService))
        {
            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

        
            var workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);
            var securityCheck = InspectionVisitSecurityCheck(businessEntityLogic, workflowEngine);

            if(!securityCheck.Item1)
            {
            
                switch (securityCheck.Item2)
                {
                    case 401:
                        _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;
                        return Ok(_uIContent);
                    case 404:
                        _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_FOUND;
                        return Ok(_uIContent);
                    case 409:
                        break; // It is completed or terminated terminated ..
                }
            
            }

            var inspectionVisit = securityCheck.Item4;
            inspectionVisit!.LastStepCode = workflowEngine.GetLastStep(ObjectId, CurrentUserAccount.UserAccountID).StepCode;

            var workflow = securityCheck.Item3;

            var report = businessEntityLogic.PrepareCompletedVisitPDFReport(inspectionVisit.InspectionVisitID, workflow.WorkflowDefinitionBusinessTypeID, CurrentUserAccount.UserAccountID);

            var pdfReportLayout = _applicationUIManager.LoadPDFObject("Layouts\\A4Layout.js");
            var pdfContent = _applicationUIManager.LoadPDFObject("inspection\\CompletedInspectionVisit.js");


            _uIContent.HTML = _applicationUIManager.PopulatePDF(pdfContent, pdfReportLayout, FormCode, report);
                        PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                  businessEntityLogic,
                  appForm,
                  inspectionVisit,
                  formContent.SuccessCallbackFunction!);

            return Ok(_uIContent);
        }

    }



    [HttpPost(Name = "SaveInspectionVisitByInstance")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult SaveInspectionVisitByInstance(FormContent formContent)
    {
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        using (var businessEntityLogic = new InspectionVisitBusinessLogic(_cacheService))
        {
            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
            var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, formContent.ApplicationFormComponentId);

            if (_uIContent.ControlsValidations.Count != 0)
            {
                PrepareUIContentAfterFailure(businessEntityLogic,
                    formContent.FormEncoder,
                    formContent.SuccessCallbackFunction!);
                return Ok(_uIContent);
            }

            var workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);
            
            var securityCheck = InspectionVisitSecurityCheck(businessEntityLogic, workflowEngine);

            if (!securityCheck.Item1)
            {
                switch (securityCheck.Item2)
                {
                    case 401:
                        _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;
                        return Ok(_uIContent);
                    case 404:
                        _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_FOUND;
                        return Ok(_uIContent);
                    case 409:
                        if (securityCheck.Item3!.StatusCode == WorkflowStatusCodes.Active &&
                            securityCheck.Item4!.LastStepCode == InspectionVisitStepCodes.VISIT_SCHEDULED)
                            break;
                        return Ok(_uIContent);
                        // It is completed or terminated terminated .. it has reason to view
                }
            }
            var workflowInstance = securityCheck.Item3!;
            //Convert to Recap Model.
            BaseEntity baseEntity = businessEntityLogic.ConvertToModel(formContent,
                                                                       ObjectsContants.INSPECTION_VISIT_EDIT,
                                                                       workflowInstance.BusinessEntityID.ToString(),
                                                                       CurrentUserAccount!.UserAccountID);

            baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);
            
            (baseEntity as InspectionVisit)!.WorkflowInstanceID = workflowInstance.GetIdentity();
            PrepareUIContentAfterSuccess(OnSuccessBehaviour.RedirectToAction,
                businessEntityLogic,
                appForm,
                baseEntity,
                formContent.SuccessCallbackFunction!);

            return Ok(_uIContent);
        }

    }




    [HttpPost(Name = "GetInspectionSiteHistoryByInstance")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetInspectionSiteHistoryByInstance(UIRenderContainer uIRenderContainer)
    {
        using (var businessEntityLogic = new InspectionVisitRequestBusinessLogic(_cacheService))
        {
            var applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, "divInpsectionSiteHistory");

            var workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

            var securityCheck = InspectionVisitSecurityCheck(businessEntityLogic, workflowEngine);

            if (!securityCheck.Item1)
            {
                switch (securityCheck.Item2)
                {
                    case 401:
                        _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;
                        return Ok(_uIContent);
                    case 404:
                        _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_FOUND;
                        return Ok(_uIContent);
                    case 409:
                        if (securityCheck.Item3!.StatusCode == WorkflowStatusCodes.Active ||
                            securityCheck.Item3!.StatusCode == WorkflowStatusCodes.Completed )
                            break;
                        else
                            return Ok(); // It is terminated .. No need to view the inspection assessment
                }
            }

            BaseEntityList inspectionSiteVisitHistory = new BaseEntityList();
            var inspectionVisit = securityCheck.Item4;


            int totalRecordsCount = 0;
            uIRenderContainer.PageSize = 5;
            var searchCriteria = new InspectionVisitRequestsAdvanceSearchCriteria()
            {
                InspectionSiteID = inspectionVisit!.InspectionSiteID,
                InspectionTypeID = inspectionVisit.InspectionTypeID,
                PageIndex = uIRenderContainer.PageIndex,
                PageSize = uIRenderContainer.PageSize
            };
            inspectionSiteVisitHistory.List = businessEntityLogic.GetCompletedInspectionHistoryForSite(searchCriteria,
                                                                                                    out totalRecordsCount);

            PopulateList(inspectionSiteVisitHistory,
                         _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML!),
                         uIRenderContainer,
                         "INSPECTION_VISIT_HISTORY_PAGINATION",
                         totalRecordsCount);

            return Ok(_uIContent);
        }

    }

    [HttpPost(Name = "GetInspectionVisitCriteriasByInstance")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetInspectionVisitCriteriasByInstance(UIRenderContainer uIRenderContainer)
    {
        using (var businessEntityLogic = new InspectionVisitCriteriaBusinessLogic(_cacheService))
        {
            var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uIRenderContainer.ApplicationFormComponentId);

            var workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

            var securityCheck = InspectionVisitSecurityCheck(businessEntityLogic, workflowEngine);

            if (!securityCheck.Item1)
            {
                switch (securityCheck.Item2)
                {
                    case 401:
                        _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;
                        return Ok(_uIContent);
                    case 404:
                        _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_FOUND;
                        return Ok(_uIContent);
                    case 409:
                        if (securityCheck.Item3!.StatusCode == WorkflowStatusCodes.Completed)
                            break; // Need to View Report
                        else
                        {
                            // It is terminated .. No need to view the inspection assessment
                            _uIContent.HTML = "";
                            return Ok(_uIContent);
                        }
                }
            }
            var workflowInstance = securityCheck.Item3;
            var activeStep = workflowEngine.GetActiveStep(ObjectId);
            if (activeStep != null && activeStep.StepCode == InspectionVisitStepCodes.VISIT_SCHEDULED)
            {
                // still not visited - no need for assessment form
                _uIContent.HTML = "";
                return Ok(_uIContent);
            }

            var htmlPath = applicationFormComponent.EditHTML;
            if(workflowInstance!.StatusCode == WorkflowStatusCodes.Completed)
            {
                htmlPath = applicationFormComponent.ReadOnlyHTML;
            }

            var supportingDocumentBusinessDocument = new SupportingDocumentBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
            var supportingDocument = (SupportingDocument) supportingDocumentBusinessDocument.GetAllByWorkflowDefinitionBusinessTypeID(workflowInstance.WorkflowDefinitionBusinessTypeID, CurrentUserAccount.UserAccountID).First();


            BaseEntityList inspectionVisitCriterias = new BaseEntityList();

            inspectionVisitCriterias.List = businessEntityLogic.GetInspectionVisitCriteriasAssessments(workflowInstance.BusinessEntityID, supportingDocument.DocumentTypeID);

            PopulateList(inspectionVisitCriterias,
                         _applicationUIManager.LoadHTML(htmlPath),
                         uIRenderContainer);

            return Ok(_uIContent);
        }

    }



    [HttpPost(Name = "GetInspectionVisitRequestStep")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetInspectionVisitRequestStep(UIRenderContainer uiRenderContainer)
    {
        using (var businessEntityLogic = new InspectionVisitRequestBusinessLogic(_cacheService))
        {
            var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId);

            var workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

            var securityCheck = InspectionVisitSecurityCheck(businessEntityLogic, workflowEngine);
            WorkflowInstanceStep workflowInstanceStep = new WorkflowInstanceStep();

            if (!securityCheck.Item1)
            {
                switch (securityCheck.Item2)
                {
                    case 401:
                        _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_AUTHORIZED;
                        return Ok(_uIContent);
                    case 404:
                        _uIContent.HTML = ApplicationUIManager.UIConstants.NOT_FOUND;
                        return Ok(_uIContent);
                    case 409:
                        break;

                }
            }

            var workflowInstance = securityCheck.Item3!;


            if (workflowInstance.StatusCode == WorkflowStatusCodes.Terminated ||
                workflowInstance.StatusCode == WorkflowStatusCodes.Completed)
            {
                workflowInstanceStep = workflowEngine.GetLastStep(ObjectId, CurrentUserAccount.UserAccountID)!;
            }
            else{

                workflowInstanceStep = workflowEngine.GetActiveStep(ObjectId)!;
                
                // for manager we 
                var inspectionVisitBusinessLogic = new InspectionVisitBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);
                var userType = inspectionVisitBusinessLogic.GetUserType(CurrentUserAccount.UserAccountID);
                if(userType == InspectionUserType.MANAGER && workflowInstanceStep.OwnerUserAccountID != CurrentUserAccount.UserAccountID)
                {
                    if (workflowInstanceStep.StepCode == InspectionVisitStepCodes.SITE_VISIT &&
                        workflowInstanceStep.StepStatusCode == WorkflowStepStatusCodes.Pending)
                    {
                        _uIContent.HTML = "";
                        return Ok(_uIContent);
                    }
                }

            }


            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), FormCode, workflowInstanceStep);

            if (workflowInstanceStep.OwnerUserAccountID == null || workflowInstanceStep.StartDate == null)
            {
                _uIContent.HTML = "";
                return Ok(_uIContent);
            }

            return Ok(_uIContent);
        }
    }

    [HttpPost(Name = "StartInspectionVisitRequest")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult StartInspectionVisitRequest(FormContent formContent)
    {
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);
        // Start Inspection Visit Action from List And Details Pages, then the common for getting the Instance Id is the following
        string instanceID = _applicationUIManager.DecryptString(formContent.ObjectId);

        using (var businessEntityLogic = new InspectionVisitRequestBusinessLogic(_cacheService))
        {
            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            if (_uIContent.ControlsValidations.Count != 0)
            {
                PrepareUIContentAfterFailure(businessEntityLogic,
                    formContent.FormEncoder,
                    formContent.SuccessCallbackFunction!);

                return Ok(_uIContent);
            }


            IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

            WorkflowInstanceStep activeStep = workflowEngine.GetActiveStep(int.Parse(instanceID));

            if (activeStep != null)
            {
                activeStep = workflowEngine.ConvertToWorkflowInstanceModel(formContent, FormCode, activeStep.GetIdentity().ToString(), CurrentUserAccount.UserAccountID) as WorkflowInstanceStep;
                activeStep.OperationType = WorkFlowStepActions.NEW_STEP_WITH_START;
                activeStep.BusinessValidationResults = businessEntityLogic.Save(activeStep, CurrentUserAccount.UserAccountID);

                PrepareUIContentAfterSuccess(OnSuccessBehaviour.RedirectToAction,
                   businessEntityLogic,
                   appForm,
                   activeStep,
                   formContent.SuccessCallbackFunction!);
            }
            return Ok(_uIContent);
        }
    }

    [HttpPost(Name = "SaveInspectionVisitCriteriaAssessment")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult SaveInspectionVisitCriteriaAssessment(FormContent formContent)
    {
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        using (var businessEntityLogic = new InspectionVisitCriteriaBusinessLogic(_cacheService))
        {
            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            if (_uIContent.ControlsValidations.Count != 0)
            {
                PrepareUIContentAfterFailure(businessEntityLogic,
                    formContent.FormEncoder,
                    formContent.SuccessCallbackFunction!);

                return Ok(_uIContent);
            }


            IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

            var instance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;

            if (instance == null)
            {
                return Ok();
            }


            var workflowInstance = workflowEngine.GetWorkflowInstance(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;
            var supportingDocumentBusinessDocument = new SupportingDocumentBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            var supportingDocument = (SupportingDocument)supportingDocumentBusinessDocument.GetAllByWorkflowDefinitionBusinessTypeID(workflowInstance.WorkflowDefinitionBusinessTypeID, CurrentUserAccount.UserAccountID).First() ;

            List<BaseEntity> baseEntities = businessEntityLogic.ConvertToListModel(formContent,
                                                                ObjectsContants.INSPECTION_VISIT_CRITERIA,
                                                                instance.BusinessEntityID,
                                                                supportingDocument.DocumentTypeID);

            foreach (var baseEntity in baseEntities)
            {
                businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);
            }

            PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                 businessEntityLogic,
                 appForm,
                 baseEntities.FirstOrDefault()!,
                 formContent.SuccessCallbackFunction!);

            return Ok(_uIContent);
        }
    }




    [HttpPost(Name = "SendInspectionVisitRequest")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult SendInspectionVisitRequest(FormContent formContent)
    {
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        using (var businessEntityLogic = new InspectionVisitRequestBusinessLogic(_cacheService))
        {

            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            if (_uIContent.ControlsValidations.Count != 0)
            {
                PrepareUIContentAfterFailure(businessEntityLogic,
                    formContent.FormEncoder,
                    formContent.SuccessCallbackFunction!);

                return Ok(_uIContent);
            }

            IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

            WorkflowInstanceStep activeStep = workflowEngine.GetActiveStep(ObjectId);

            if (activeStep != null)
            {
                activeStep = workflowEngine.ConvertToWorkflowInstanceModel(formContent, FormCode, activeStep.GetIdentity().ToString(), CurrentUserAccount.UserAccountID) as WorkflowInstanceStep;
                activeStep.OperationType = WorkFlowStepActions.NEW_STEP;

                activeStep.BusinessValidationResults = businessEntityLogic.Save(activeStep, CurrentUserAccount.UserAccountID);

                PrepareUIContentAfterSuccess(OnSuccessBehaviour.RedirectToAction,
                   businessEntityLogic,
                   appForm,
                   activeStep,
                   formContent.SuccessCallbackFunction!);
            }
            return Ok(_uIContent);
        }

    }


    [HttpPost(Name = "CancelInspectionVisitRequest")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult CancelInspectionVisitRequest(FormContent formContent)
    {
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        using (var businessEntityLogic = new InspectionVisitRequestBusinessLogic(_cacheService))
        {
            var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
            if (_uIContent.ControlsValidations.Count != 0)
            {
                PrepareUIContentAfterFailure(businessEntityLogic,
                    formContent.FormEncoder,
                    formContent.SuccessCallbackFunction!);

                return Ok(_uIContent);
            }

            IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

            WorkflowInstanceStep? activeStep = workflowEngine.GetActiveStep(ObjectId);
            if (activeStep != null)
            {
                //Convert to Recap Model.
                activeStep =
                    workflowEngine.ConvertToWorkflowInstanceModel(formContent, FormCode, activeStep.GetIdentity().ToString(), CurrentUserAccount.UserAccountID) as WorkflowInstanceStep;

                activeStep.OperationType = WorkFlowStepActions.CANCEL_STEP;

                activeStep.BusinessValidationResults = businessEntityLogic.Save(activeStep, CurrentUserAccount.UserAccountID);

                PrepareUIContentAfterSuccess(OnSuccessBehaviour.RedirectToAction,
                    businessEntityLogic,
                    appForm,
                    activeStep,
                    formContent.SuccessCallbackFunction!);
            }
            return Ok(_uIContent);
        }

    }


    private Tuple<bool, int, WorkflowInstance?, VW_INSPECTION_VISIT?> InspectionVisitSecurityCheck(BaseBusinessLogic businessEntityLogic, WorkflowEngine workflowEngine)
    {
        var inspectionVisitBusinessLogic = new InspectionVisitBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);
        var userType = inspectionVisitBusinessLogic.GetUserType(CurrentUserAccount.UserAccountID);

        if(userType == null)
        {
            // User Does not has access to inspection module at all
            return Tuple.Create<bool, int, WorkflowInstance?, VW_INSPECTION_VISIT?>(false, 401, null, null);
        }

        var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;
        if (workflowInstance == null)
        {
            // Not Found
            return Tuple.Create<bool, int, WorkflowInstance?, VW_INSPECTION_VISIT?>(false, 404, null, null);
        }

        VW_INSPECTION_VISIT? inspectionVisit = null;
        inspectionVisit = inspectionVisitBusinessLogic.Get(workflowInstance.BusinessEntityID, CurrentUserAccount.UserAccountID) as VW_INSPECTION_VISIT;
        inspectionVisit!.LastStepCode = workflowEngine.GetLastStep(ObjectId, CurrentUserAccount.UserAccountID)!.StepCode;
        var inspectionConfiguration = inspectionVisitBusinessLogic.GetInspectionBusinessConfiguration();
        inspectionVisit!.ConfiguredVisitPeriod = inspectionConfiguration.VisitPeriod;

        if (inspectionVisit == null)
        {
            // Not Found
            return Tuple.Create<bool, int, WorkflowInstance?, VW_INSPECTION_VISIT?>(false, 404, null, null);
        }

        if(workflowInstance.StatusCode == WorkflowStatusCodes.Active)
        {
            if (inspectionVisit.InspectorUserAccountID != CurrentUserAccount.UserAccountID)
            {
                if (userType == InspectionUserType.INSPECTOR)
                {
                    return Tuple.Create<bool, int, WorkflowInstance?, VW_INSPECTION_VISIT?>(false, 401, null, null);
                }
                else
                {
                    return Tuple.Create<bool, int, WorkflowInstance?, VW_INSPECTION_VISIT?>(false, 409, workflowInstance, inspectionVisit);
                }
            }
                
        }
        else
        {
            if(userType == InspectionUserType.INSPECTOR)
            {
                var userInspectionSiteTypeResponsibleFor = inspectionVisitBusinessLogic.GetInspectionSiteTypeUserResponsibleFor(CurrentUserAccount.UserAccountID);
                if (!userInspectionSiteTypeResponsibleFor.Contains(inspectionVisit.InspectionSiteTypeID))
                    return Tuple.Create<bool, int, WorkflowInstance?, VW_INSPECTION_VISIT?>(false, 401, null, null);
            }
            return Tuple.Create<bool, int, WorkflowInstance?, VW_INSPECTION_VISIT?>(false, 409, workflowInstance, inspectionVisit);

        }



        return Tuple.Create<bool, int, WorkflowInstance?, VW_INSPECTION_VISIT?>(true, 200, workflowInstance, inspectionVisit);

    }
}
