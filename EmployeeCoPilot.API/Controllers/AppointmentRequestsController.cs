using EmployeeCoPilot.API.ActionFilters;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.AppointmentManagement;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement.Engine;
using EmployeeCoPilot.DataAccess.DTO;
using EmployeeCoPilot.DataAccess.DTOs;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Appointments;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using Microsoft.AspNetCore.Mvc;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.API.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class AppointmentRequestsController : BaseApiController
{
    public AppointmentRequestsController(ApplicationUIManager applicationUIManager,
        UIContent uIContent,
        CacheService cacheService) : base(applicationUIManager, uIContent, cacheService)
    {
    }

    // const
    private const string pendingReviewAppointmentRequestsListComponentId = "divPendingReviewAppointmentRequestsList";
    private const string pendingReviewAppointmentRequestsListPaginationActionCode = "PENDING_REVIEW_APPOINTMENT_REQUESTS_LIST";

    private const string delegatedAppointmentRequestsListComponentId = "divDelegatedAppointmentRequestsList";
    private const string delegatedAppointmentRequestsListPaginationActionCode = "DELEGATED_APPOINTMENT_REQUESTS_LIST";

    private const string divPendingVisitAppointmentRequestsListComponentId = "divPendingVisitAppointmentRequestsList";
    private const string pendingVisitAppointmentRequestsListPaginationActionCode = "PENDING_VISIT_APPOINTMENT_REQUESTS_LIST";



    private const string onGoingAppointmentVisitRequestsListComponentId = "divOnGoingAppointmentVisitRequestsList";
    private const string onGoingAppointmentVisitRequestsListPaginationActionCode = "ONGOLING_APPOINTMENT_VISIT_REQUESTS_LIST";

    private const string completedAppointmentVisitRequestsListComponentId = "divCompletedAppointmentVisitRequestsList";
    private const string completedAppointmentVisitRequestsListPaginationActionCode = "COMPLETED_APPOINTMENT_VISIT_REQUESTS_LIST";

    private const string cancelledAppointmentVisitRequestsListComponentId = "divCancelledAppointmentVisitRequestsList";
    private const string cancelledAppointmentVisitRequestsListPaginationActionCode = "CANCELLED_APPOINTMENT_VISIT_REQUESTS_LIST";



    [HttpPost(Name = "GetPendingReviewAppointmentRequestsList")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public async Task<IActionResult> GetPendingReviewAppointmentRequestsList(UIRenderContainer uiRenderContainer)
    {
        return await GetAppointmentRequestsList(uiRenderContainer,
            pendingReviewAppointmentRequestsListComponentId,
            pendingReviewAppointmentRequestsListPaginationActionCode);
    }

    [HttpPost(Name = "GetDelegatedAppointmentRequestsList")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public async Task<IActionResult> GetDelegatedAppointmentRequestsList(UIRenderContainer uiRenderContainer)
    {
        return await GetAppointmentRequestsList(uiRenderContainer,
           delegatedAppointmentRequestsListComponentId,
           delegatedAppointmentRequestsListPaginationActionCode);
    }

    [HttpPost(Name = "GetPendingVisitAppointmentRequestsList")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public async Task<IActionResult> GetPendingVisitAppointmentRequestsList(UIRenderContainer uiRenderContainer)
    {
        return await GetAppointmentRequestsList(uiRenderContainer,
           divPendingVisitAppointmentRequestsListComponentId,
           pendingVisitAppointmentRequestsListPaginationActionCode);
    }



    [HttpPost(Name = "GetOnGoingAppointmentVisitRequestsList")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public async Task<IActionResult> GetOnGoingAppointmentVisitRequestsList(UIRenderContainer uiRenderContainer)
    {
        return await GetAppointmentRequestsList(uiRenderContainer,
           onGoingAppointmentVisitRequestsListComponentId,
           onGoingAppointmentVisitRequestsListPaginationActionCode);
    }

    [HttpPost(Name = "GetCompletedAppointmentVisitRequestsList")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public async Task<IActionResult> GetCompletedAppointmentVisitRequestsList(UIRenderContainer uiRenderContainer)
    {
        return await GetAppointmentRequestsList(uiRenderContainer,
           completedAppointmentVisitRequestsListComponentId,
           completedAppointmentVisitRequestsListPaginationActionCode);
    }

    [HttpPost(Name = "GetCancelledAppointmentVisitRequestsList")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public async Task<IActionResult> GetCancelledAppointmentVisitRequestsList(UIRenderContainer uiRenderContainer)
    {
        return await GetAppointmentRequestsList(uiRenderContainer,
           cancelledAppointmentVisitRequestsListComponentId,
           cancelledAppointmentVisitRequestsListPaginationActionCode);
    }



    private async Task<IActionResult> GetAppointmentRequestsList(UIRenderContainer uIRenderContainer,
                                                                         string applicationFormComponentId,
                                                                         string paginationActionCode)
    {

        using (var businessEntityLogic = new AppointmentRequestBusinessLogic(_cacheService))
        {
            ApplicationFormComponent applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, applicationFormComponentId);

            BaseEntityList appointmentRequests = new BaseEntityList();

           
            var advanceSearchCriteria = FormatBusinessRequestsSearchCriteris<AppointmentsAdvanceSearchCriteria>(BusinesTypeCodes.SERVICE_APPOINTMENT,
                                                                                                                            null,
                                                                                                                            uIRenderContainer);

            advanceSearchCriteria.PageIndex = uIRenderContainer.PageIndex;
            advanceSearchCriteria.PageSize = uIRenderContainer.PageSize;
            advanceSearchCriteria.CurrentLoggedInUserID = CurrentUserAccount.UserAccountID;

            if (uIRenderContainer.SearchCriterias != null && uIRenderContainer.SearchCriterias.Count > 0)
            {
                advanceSearchCriteria.CustomerTypeID = GetSearchCriteriaValue<int?>(uIRenderContainer.SearchCriterias, AppointmentSearchCriteriasForDropDown.CUSTOMER_TYPE_ID);
                advanceSearchCriteria.CustomerName = GetSearchCriteriaValue<string?>(uIRenderContainer.SearchCriterias, AppointmentSearchCriteriasForDropDown.CUSTOMER_NAME);
                advanceSearchCriteria.CustomerEmail = GetSearchCriteriaValue<string?>(uIRenderContainer.SearchCriterias, AppointmentSearchCriteriasForDropDown.CUSTOMER_EMAIL);
                advanceSearchCriteria.RequestedDateFrom = GetSearchCriteriaValue<DateOnly?>(uIRenderContainer.SearchCriterias, AppointmentSearchCriteriasForDropDown.REQUESTED_DATE_FROM);
                advanceSearchCriteria.RequestedDateTo = GetSearchCriteriaValue<DateOnly?>(uIRenderContainer.SearchCriterias, AppointmentSearchCriteriasForDropDown.REQUESTED_DATE_TO);
                advanceSearchCriteria.VisitCategoryID = GetSearchCriteriaValue<int?>(uIRenderContainer.SearchCriterias, AppointmentSearchCriteriasForDropDown.VISIT_CATEGORY_ID);
                advanceSearchCriteria.VisitReason = GetSearchCriteriaValue<string?>(uIRenderContainer.SearchCriterias, AppointmentSearchCriteriasForDropDown.VISIT_REASON);
                advanceSearchCriteria.VisitOutcomeID = GetSearchCriteriaValue<int?>(uIRenderContainer.SearchCriterias, AppointmentSearchCriteriasForDropDown.VISIT_OUTCOME_ID);
                advanceSearchCriteria.VisitNotes = GetSearchCriteriaValue<string?>(uIRenderContainer.SearchCriterias, AppointmentSearchCriteriasForDropDown.VISIT_NOTES);
                advanceSearchCriteria.CompletedDateFrom = GetSearchCriteriaValue<DateTime?>(uIRenderContainer.SearchCriterias, AppointmentSearchCriteriasForDropDown.COMPLETED_DATE_FROM);
                advanceSearchCriteria.CompletedDateTo = GetSearchCriteriaValue<DateTime?>(uIRenderContainer.SearchCriterias, AppointmentSearchCriteriasForDropDown.COMPLETED_DATE_TO);
                appointmentRequests.SearchText = advanceSearchCriteria.SearchText = GetSearchCriteriaValue<string?>(uIRenderContainer.SearchCriterias, AppointmentSearchCriteriasForDropDown.SEARCH_TEXT);
            }

            int totalRecordsCount = 0;

            var appointmentBusinessLogic = new AppointmentBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);
            int? serviceID = null;
            var userType = appointmentBusinessLogic.GetUserType(CurrentUserAccount.UserAccountID, out serviceID);


            switch (applicationFormComponentId)
            {
                case pendingReviewAppointmentRequestsListComponentId:
                    appointmentRequests.List = businessEntityLogic.GetPendingReviewAppointments(advanceSearchCriteria, out totalRecordsCount);
                    break;

                case delegatedAppointmentRequestsListComponentId:
                    appointmentRequests.List = businessEntityLogic.GetDelegatedAppointments(advanceSearchCriteria, out totalRecordsCount);
                    break;

                case divPendingVisitAppointmentRequestsListComponentId:
                    appointmentRequests.List = businessEntityLogic.GetPendingVisitAppointments(advanceSearchCriteria, out totalRecordsCount);
                    break;

                case onGoingAppointmentVisitRequestsListComponentId:
                    appointmentRequests.List = businessEntityLogic.GetOnGoingAppointmentVisits(advanceSearchCriteria, out totalRecordsCount);
                    break;

                case completedAppointmentVisitRequestsListComponentId:
                    appointmentRequests.List = businessEntityLogic.GetCompletedAppointmentVisits(advanceSearchCriteria, out totalRecordsCount);
                    break;

                case cancelledAppointmentVisitRequestsListComponentId:
                    appointmentRequests.List = businessEntityLogic.GetCancelledAppointmentVisits(advanceSearchCriteria, out totalRecordsCount);
                    break;
                
                default:
                    appointmentRequests.List = new List<BaseEntity>();
                    break;
            }

            
            PopulateList(appointmentRequests,
                         _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML),
                         uIRenderContainer,
                         paginationActionCode,
                         totalRecordsCount);

            return Ok(_uIContent);
        }

    }

    
    [HttpPost(Name = "GetAppointmentByInstance")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetAppointmentByInstance(UIRenderContainer uiRenderContainer)
    {
        using (var businessEntityLogic = new AppointmentRequestBusinessLogic(_cacheService))
        {
            var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId);
            var workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);
            var securityCheck = AppointmentSecurityCheck(businessEntityLogic, workflowEngine);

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

            var appointment = securityCheck.Item5;

            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), 
                                                                     FormCode,
                                                                     appointment);

            return Ok(_uIContent);
        }

    }

    [HttpPost(Name = "GetAppointmentOutComeByInstance")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetAppointmentOutComeByInstance(UIRenderContainer uiRenderContainer)
    {
        using (var businessEntityLogic = new AppointmentRequestBusinessLogic(_cacheService))
        {
            var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId);
            var workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);
            var securityCheck = AppointmentSecurityCheck(businessEntityLogic, workflowEngine);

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
                    case 409:// It is completed or terminated terminated ..
                        if (securityCheck.Item3!.StatusCode == WorkflowStatusCodes.Terminated ||
                            securityCheck.Item4!.StepCode != AppointmentServiceStepCodes.APPOINTMENT_VISIT_COMPLETION ||
                            (
                              securityCheck.Item4!.StepCode == AppointmentServiceStepCodes.APPOINTMENT_VISIT_COMPLETION &&
                              securityCheck.Item4!.StepStatusCode == WorkflowStepStatusCodes.Pending &&
                              securityCheck.Item4!.StartDate == null
                            )
                           )
                            return Ok();
                        break; 
                }
            
            }
            var workflowInstance = securityCheck.Item3!;
            var html = "";
            if (workflowInstance.StatusCode == WorkflowStatusCodes.Completed) {
                html = _applicationUIManager.LoadHTML(applicationFormComponent.ReadOnlyHTML);
            }
            else {
                html = _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML);
            }

            var appointment = securityCheck.Item5!;
            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(html, 
                                                                     FormCode,
                                                                     appointment);

            return Ok(_uIContent);
        }

    }

    [HttpPost(Name = "SaveAppointmentVisitOutCome")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult SaveAppointmentVisitOutCome(FormContent formContent)
    {
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        using (var businessEntityLogic = new AppointmentBusinessLogic(_cacheService))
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

            var securityCheck = AppointmentSecurityCheck(businessEntityLogic, workflowEngine);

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
                        break; // It is completed or terminated terminated .. it has reason to view
                }
            }
            var workflowInstance = securityCheck.Item3!;
            //Convert to Recap Model.
            BaseEntity baseEntity = businessEntityLogic.ConvertToModel(formContent,
                                                                       ObjectsContants.APPOINTMENT_EDIT,
                                                                       workflowInstance.BusinessEntityID.ToString(),
                                                                       CurrentUserAccount!.UserAccountID);

            baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);
           
            if(baseEntity.BusinessValidationResults.Count == 0)
            {
                var workflowInstanceStep = securityCheck.Item4!;
                workflowInstanceStep.OperationType = WorkFlowStepActions.NEW_STEP;

                var appointmentRequestBusinessLogic = new AppointmentRequestBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);
                baseEntity.BusinessValidationResults = appointmentRequestBusinessLogic.Save(workflowInstanceStep, CurrentUserAccount.UserAccountID);
            }


            (baseEntity as Appointment)!.WorkflowInstanceID = workflowInstance.GetIdentity();
            PrepareUIContentAfterSuccess(OnSuccessBehaviour.RedirectToAction,
                businessEntityLogic,
                appForm,
                baseEntity,
                formContent.SuccessCallbackFunction!);

            return Ok(_uIContent);
        }

    }

    [HttpPost(Name = "GetAppointmentRequestStep")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
    public IActionResult GetAppointmentRequestStep(UIRenderContainer uiRenderContainer)
    {
        using (var businessEntityLogic = new AppointmentRequestBusinessLogic(_cacheService))
        {
            var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId);

            var workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

            var securityCheck = AppointmentSecurityCheck(businessEntityLogic, workflowEngine);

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
                        if (securityCheck.Item4!.StepCode == AppointmentServiceStepCodes.APPOINTMENT_VISIT_COMPLETION &&
                            securityCheck.Item4!.StepStatusCode == WorkflowStepStatusCodes.Pending &&
                            securityCheck.Item4!.StartDate != null)
                        {
                            // in this case he just want to save and finalize request in another component
                            return Ok();
                        }
                        break;
                }
            }

            WorkflowInstanceStep workflowInstanceStep = new WorkflowInstanceStep();
            workflowInstanceStep = securityCheck.Item4!;

            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), FormCode, workflowInstanceStep);
            return Ok(_uIContent);
        }
    }

    [HttpPost(Name = "DelegateAppointmentRequest")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult DelegateAppointmentRequest(FormContent formContent)
    {
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        using (var businessEntityLogic = new AppointmentRequestBusinessLogic(_cacheService))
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
                activeStep.OperationType = WorkFlowStepActions.NEW_STEP_WITH_PICK;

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
    
    [HttpPost(Name = "StartAppointmentRequest")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult StartAppointmentRequest(FormContent formContent)
    {
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        using (var businessEntityLogic = new AppointmentRequestBusinessLogic(_cacheService))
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
                activeStep.OperationType = WorkFlowStepActions.START_STEP;

                activeStep.BusinessValidationResults = businessEntityLogic.Save(activeStep, CurrentUserAccount.UserAccountID);

                PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                   businessEntityLogic,
                   appForm,
                   activeStep,
                   formContent.SuccessCallbackFunction!);
            }
            return Ok(_uIContent);
        }

    }


    [HttpPost(Name = "SendAppointmentRequest")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult SendAppointmentRequest(FormContent formContent)
    {
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        using (var businessEntityLogic = new AppointmentRequestBusinessLogic(_cacheService))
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


    [HttpPost(Name = "CancelAppointmentRequest")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult CancelAppointmentRequest(FormContent formContent)
    {
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        using (var businessEntityLogic = new AppointmentRequestBusinessLogic(_cacheService))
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

    [HttpPost(Name = "GetDelegatedUsers")]
    [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
    public IActionResult GetDelegatedUsers(UIRenderContainer uIRenderContainer)
    {
        using (var businessEntityLogic = new AppointmentBusinessLogic(_cacheService))
        {
            var workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);
           
            var securityCheck = AppointmentSecurityCheck(businessEntityLogic, workflowEngine);
            
            var delegatedUserList = new BaseEntityList();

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
                        break; // It is completed or terminated terminated .. it has reason to view
                }
            }
            var appointment = securityCheck.Item5!;

            var serviceConfiguration = businessEntityLogic.GetServiceAppointmentConfiguration(appointment.RequestedServiceID);

            var userBusinessLogic = new UserAccountBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
            delegatedUserList.List = new List<BaseEntity>();
            foreach (var user in serviceConfiguration.RequestDelegationToUserAccountIDs)
            {
                var userAccount = userBusinessLogic.Get(user, CurrentUserAccount.UserAccountID);
                delegatedUserList.List.Add(userAccount);    
            }
            string autoCompleteHTML = _applicationUIManager.LoadHTML("\\AppointmentRequests\\DelegatedUserList.html");

            PopulateList(delegatedUserList,
                    autoCompleteHTML,
                    uIRenderContainer);

            return Ok(_uIContent);
        }

    }


    private Tuple<bool, int, WorkflowInstance?, WorkflowInstanceStep?, VW_APPOINTMENT?> AppointmentSecurityCheck(BaseBusinessLogic businessEntityLogic, WorkflowEngine workflowEngine)
    {
        var appointmentBusinessLogic = new AppointmentBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);
        int? serviceID = null;
        var userType = appointmentBusinessLogic.GetUserType(CurrentUserAccount.UserAccountID, out serviceID);


        if(userType == null)
        {
            // User Does not has access to appointment module at all
            return Tuple.Create<bool, int, WorkflowInstance?, WorkflowInstanceStep?, VW_APPOINTMENT?>(false, 401, null, null, null);
        }

        var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;
        if (workflowInstance == null)
        {
            // Not Found
            return Tuple.Create<bool, int, WorkflowInstance?, WorkflowInstanceStep?, VW_APPOINTMENT?>(false, 404, null, null, null);
        }

        VW_APPOINTMENT? appointment = null;

        appointment = appointmentBusinessLogic.Get(workflowInstance.BusinessEntityID, CurrentUserAccount.UserAccountID) as VW_APPOINTMENT;
        
        if (appointment == null)
        {
            // Not Found
            return Tuple.Create<bool, int, WorkflowInstance?, WorkflowInstanceStep?, VW_APPOINTMENT?>(false, 404, null, null, null);
        }

        // Get Workflow Step
        WorkflowInstanceStep workflowInstanceStep = null;
        if (workflowInstance.StatusCode == WorkflowStatusCodes.Terminated ||
            workflowInstance.StatusCode == WorkflowStatusCodes.Completed)
        {
            workflowInstanceStep = workflowEngine.GetLastStep(ObjectId, CurrentUserAccount.UserAccountID);
        }
        else
        {
            workflowInstanceStep = workflowEngine.GetActiveStep(ObjectId);
        }
        appointment!.LastStepCode = workflowInstanceStep!.StepCode;
        appointment!.UserType = userType;

        if(workflowInstanceStep.OwnerUserAccountID != CurrentUserAccount.UserAccountID &&
            serviceID != appointment.RequestedServiceID &&
            userType == AppointmentUserType.MAIN_SERVICE_REQUEST_RECEIVER)
        {
            return Tuple.Create<bool, int, WorkflowInstance?, WorkflowInstanceStep?, VW_APPOINTMENT?>(false, 401, null, null, null);
        }


        if (workflowInstanceStep.OwnerUserAccountID != CurrentUserAccount.UserAccountID &&
            userType == AppointmentUserType.SERVICE_REQUEST_DELEGATER)

        {
            return Tuple.Create<bool, int, WorkflowInstance?, WorkflowInstanceStep?, VW_APPOINTMENT?>(false, 401, null, null, null);
        }

        return Tuple.Create<bool, int, WorkflowInstance?, WorkflowInstanceStep?, VW_APPOINTMENT?>(false, 409, workflowInstance, workflowInstanceStep, appointment);

    }
}
