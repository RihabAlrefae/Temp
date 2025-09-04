using EmployeeCoPilot.API.ActionFilters;
using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.API.NotificationsHelper;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.NotificationManagement;
using EmployeeCoPilot.BusinessLogic.ServiceCatalogueManagement;
using EmployeeCoPilot.BusinessLogic.ServiceCatalogueRequestsManagement;
using EmployeeCoPilot.BusinessLogic.SupportingDocumentManagement;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement.Engine;
using EmployeeCoPilot.DataAccess.DTO;
using EmployeeCoPilot.DataAccess.DTOs;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.ServiceCatalogue;
using EmployeeCoPilot.DataAccess.Models.SupportingDocuments;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class ServiceCatalogueRequestController : BaseApiController
    {
        private readonly AppSettings _appSettings;
        public ServiceCatalogueRequestController(ApplicationUIManager applicationUIManager,
             UIContent uIContent,
             CacheService cacheService, IOptions<AppSettings> appSettings) : base(applicationUIManager, uIContent, cacheService)
        {
            _appSettings = appSettings.Value;
        }

        // const
        private const string assignedPendingRequestsComponentId = "divServiceAssignedPendingCatalogueRequestList";
        private const string assignedPendingRequestsPaginationActionCode = "ASSIGNED_PENDING_SERVICE_CATALOGURE_REQUESTS_LIST";

        private const string assignedNotStartedRequestsComponentId = "divServiceAssignedNotStartedCatalogueRequestList";
        private const string assignedNotStartedRequestsPaginationActionCode = "ASSIGNED_NOT_STARTED_SERVICE_CATALOGURE_REQUESTS_LIST";

        private const string inQueueRequestsComponentId = "divServiceInQueueCatalogueRequestList";
        private const string inQueueRequestsPaginationActionCode = "IN_QUEUE_SERVICE_CATALOGURE_REQUESTS_LIST";

        private static readonly Dictionary<string, (string ArabicHeader, string EnglishHeader, string ArabicFooter, string EnglishFooter)> Messages =
       new Dictionary<string, (string, string, string, string)>
       {
           ["Send_Request"] = (" قام بتقديم طلب جديد للخدمة بعنوان ", " has submitted a new service request titled", "يرجى مراجعة التفاصيل واتخاذ الإجراء المناسب من خلال الرابط أدناه", "Please review the details and take appropriate action using the link below"),
           ["Return_Request"] = (" قام بإعادة الطلب للمراجعة، عنوان الخدمة ", " has returned the request for review, Service titl", "يرجى مراجعة التفاصيل واتخاذ الإجراء المناسب من خلال الرابط أدناه", "Please review the details and take appropriate action using the link below"),
           ["Cancel_Workflow"] = (" قام بالغاء طلب الخدمة بعنوان ", " has canceled the service request titled", "تم إلغاء الطلب نهائياً ولا يتطلب أي إجراء إضافي", "The request has been permanently canceled and requires no further action"),
           ["Approve_Request"] = (" قام بالموافقة على طلب الخدمة بعنوان ", " has approved the service request titled", "تم نقل الطلب للمرحلة التالية، يمكنك متابعة الإجراءات من خلال الرابط أدناه", "The request has been moved to the next stage. You can continue the process using the link below"),
           ["Reject_Request"] = (" قام برفض طلب الخدمة بعنوان ", " has rejected a request to service titled", string.Empty, string.Empty),
           ["Final_Approval"] = (" قام بالموافقة على اعتماد طلب الخدمة نهائياً بعنوان", " has given the final approval for the service request titled", string.Empty, string.Empty),
           ["Escalate_Request"] = ("تم تصعيد طلب الخدمة بعنوان", " The service request has been escalated titled", "يمكنك مراجعة الطلب من خلال الرابط التالي", "You can Review and approve using the link below:"),
           ["Assign_Request"] = ("تم تعيين طلب الخدمة بعنوان", " The service request has been assigned titled", "يمكنك مراجعة الطلب من خلال الرابط التالي", "You can Review and approve using the link below:")
       };

        #region Controller Endpoints

        [HttpPost(Name = "GetAssignedPendingServiceCatalogueRequestsList")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
        public async Task<IActionResult> GetAssignedPendingServiceCatalogueRequestsList(UIRenderContainer uiRenderContainer)
        {
            return await GetServiceCatalogueRequestsList(uiRenderContainer,
                assignedPendingRequestsComponentId,
                assignedPendingRequestsPaginationActionCode);
        }

        [HttpPost(Name = "GetAssignedNotStartedServiceCatalogueRequestsList")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
        public async Task<IActionResult> GetAssignedNotStartedServiceCatalogueRequestsList(UIRenderContainer uiRenderContainer)
        {
            return await GetServiceCatalogueRequestsList(uiRenderContainer,
               assignedNotStartedRequestsComponentId,
               assignedNotStartedRequestsPaginationActionCode);
        }

        [HttpPost(Name = "GetInQueueServiceCatalogueRequestsList")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
        public async Task<IActionResult> GetInQueueServiceCatalogueRequestsList(UIRenderContainer uiRenderContainer)
        {
            return await GetServiceCatalogueRequestsList(uiRenderContainer,
                         inQueueRequestsComponentId,
                         inQueueRequestsPaginationActionCode);
        }

        #endregion

        #region Controller Commone function
        private async Task<IActionResult> GetServiceCatalogueRequestsList(UIRenderContainer uIRenderContainer,
                                                                          string applicationFormComponentId,
                                                                          string paginationActionCode)
        {

            using (var businessEntityLogic = new ServiceCatalogueRequestBusinessLogic(_cacheService))
            {
                ApplicationFormComponent applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, applicationFormComponentId);

                BaseEntityList serviceCatalogueRequests = new BaseEntityList();


                var advanceSearchCriteria = FormatBusinessRequestsSearchCriteris<ServiceCatalogueRequestsAdvanceSearchCriteria>(BusinesTypeCodes.SERVICE_CATALOGUE,
                                                                                                                                null,
                                                                                                                                uIRenderContainer);

                advanceSearchCriteria.PageIndex = uIRenderContainer.PageIndex;
                advanceSearchCriteria.PageSize = uIRenderContainer.PageSize;
                advanceSearchCriteria.CurrentLoggedInUserID = CurrentUserAccount.UserAccountID;

                if (uIRenderContainer.SearchCriterias != null)
                {
                    advanceSearchCriteria.ServiceArabicName = GetSearchCriteriaValue<string?>(uIRenderContainer.SearchCriterias, ServiceCataloueRequestSearchCriterias.SERVICE_ARABIC_NAME);
                    advanceSearchCriteria.BaseServiceID = GetSearchCriteriaValue<int?>(uIRenderContainer.SearchCriterias, ServiceCataloueRequestSearchCriterias.BASE_SERVICE_ID);
                    advanceSearchCriteria.ServiceCode = GetSearchCriteriaValue<string?>(uIRenderContainer.SearchCriterias, ServiceCataloueRequestSearchCriterias.SERVICE_CODE);
                    advanceSearchCriteria.BusinessOwnerID = GetSearchCriteriaValue<int?>(uIRenderContainer.SearchCriterias, ServiceCataloueRequestSearchCriterias.BUSINESS_OWNER_ID);
                    var stepCode = GetSearchCriteriaValue<string?>(uIRenderContainer.SearchCriterias, ServiceCataloueRequestSearchCriterias.STEP_CODE);
                    advanceSearchCriteria.StepCodes = string.IsNullOrWhiteSpace(stepCode)
                        ? null
                        : new[] { stepCode };
                    serviceCatalogueRequests.SearchText = advanceSearchCriteria.SearchText = GetSearchCriteriaValue<string?>(uIRenderContainer.SearchCriterias, ServiceCataloueRequestSearchCriterias.SERACH_TEXT);

                }
                int totalRecordsCount = 0;

                switch (applicationFormComponentId)
                {
                    case assignedPendingRequestsComponentId:
                        serviceCatalogueRequests.List = businessEntityLogic.GetAssignedPendingServiceCatalogueRequestsList(advanceSearchCriteria, out totalRecordsCount);
                        break;
                    case assignedNotStartedRequestsComponentId:
                        serviceCatalogueRequests.List = businessEntityLogic.GetAssignedNotStartedServiceCatalogueRequestsList(advanceSearchCriteria, out totalRecordsCount);
                        break;
                    case inQueueRequestsComponentId:
                        serviceCatalogueRequests.List = businessEntityLogic.GetInQueueServiceCatalogueRequestsList(advanceSearchCriteria, out totalRecordsCount);
                        break;
                    default:
                        serviceCatalogueRequests.List = null;
                        break;
                }

                PopulateList(serviceCatalogueRequests,
                             _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML),
                             uIRenderContainer,
                             paginationActionCode,
                             totalRecordsCount);

                return Ok(_uIContent);
            }

        }
        #endregion

        [HttpPost(Name = "CancelRequest")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
        public IActionResult CancelRequest(FormContent formContent)
        {
            _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

            using (var businessEntityLogic = new ServiceCatalogueRequestBusinessLogic(_cacheService))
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

                    activeStep.OperationType = "Cancel_Workflow";

                    activeStep.BusinessValidationResults = businessEntityLogic.Save(activeStep, CurrentUserAccount.UserAccountID);

                    if (activeStep != null && (businessEntityLogic.BusinessValidationResults == null || businessEntityLogic.BusinessValidationResults.Count == 0))
                    {

                        #region Notification

                        string operationType = activeStep.OperationType;
                        var workflowDefinitionStep = workflowEngine.GetWorkflowDefinitionStep(activeStep.WorkflowDefinitionStepID, CurrentUserAccount.UserAccountID) as WorkflowDefinitionStep;
                        if (!workflowDefinitionStep.IsStart)
                        {
                            NotificationInfo(businessEntityLogic, workflowEngine, activeStep, appForm, activeStep.OperationType);

                        }

                        #endregion
                    }

                    PrepareUIContentAfterSuccess(OnSuccessBehaviour.RedirectToAction,
                        businessEntityLogic,
                        appForm,
                        activeStep,
                        formContent.SuccessCallbackFunction!);
                }
                return Ok(_uIContent);
            }

        }

        [HttpPost(Name = "SendRequest")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
        public IActionResult SendRequest(FormContent formContent)
        {
            _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

            using (var businessEntityLogic = new ServiceCatalogueRequestBusinessLogic(_cacheService))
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
                    activeStep.OperationType = "Send_Request";

                    #region Notification
                    string operationType = activeStep.OperationType;
                    var workflowDefinitionStep = workflowEngine.GetWorkflowDefinitionStep(activeStep.WorkflowDefinitionStepID, CurrentUserAccount.UserAccountID) as WorkflowDefinitionStep;
                    if (workflowDefinitionStep.IsEnd)
                        operationType = "Final_Approval";
                    else if (workflowDefinitionStep.IsStart)
                        operationType = "Send_Request";
                    else
                        operationType = "Approve_Request";

                    NotificationInfo(businessEntityLogic, workflowEngine, activeStep, appForm, operationType);

                    #endregion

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

        private void NotificationInfo(ServiceCatalogueRequestBusinessLogic businessEntityLogic, IWorkflowEngine workflowEngine, WorkflowInstanceStep activeStep,
                ApplicationForm applicationForm, string operationType)
        {
            var notificationTemplateBusinessLogic = new NotificationTemplateBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
            var notificationTemplate = notificationTemplateBusinessLogic.GetByStepId(activeStep.WorkflowDefinitionStepID, CurrentUserAccount.UserAccountID) as NotificationTemplate;

            if (notificationTemplate != null)
            {
                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;
                var serviceCatalogueItem = businessEntityLogic.GetServiceCatalogueItemByWorkflowInstance(ObjectId, CurrentUserAccount.UserAccountID) as VW_SERVICE_CATALOGUE_ITEM;
                string serviceTypeNameArabic = new LookupManager(_cacheService).GetAllByLookupCode(CacheServiceHelper.CachedConstants.SERVICE_TYPES).Find(x => x.Value == serviceCatalogueItem.TypeID.ToString()).Text.ToString();
                string serviceTypeNameEnglish = new LookupManager(_cacheService).GetAllByLookupCode(CacheServiceHelper.CachedConstants.SERVICE_TYPES).Find(x => x.Value == serviceCatalogueItem.TypeID.ToString()).TextEnglish.ToString();
                string websiteURL = _appSettings.WebsiteURL;

                NotificationEntity notificationEntity = new NotificationEntity
                {
                    StepOwnerName = CurrentUserAccount.Username,
                    ServiceArabicName = serviceCatalogueItem.ServiceNameArabic,
                    ServiceEnglishName = serviceCatalogueItem.ServiceNameEnglish,
                    ServiceCode = serviceCatalogueItem.ServiceCode,
                    ArabicServiceBusinessOwner = serviceCatalogueItem.ArabicBusinessOwnerName,
                    EnglishServiceBusinessOwner = serviceCatalogueItem.EnglishBusinessOwnerName,
                    ArabicServiceType = serviceTypeNameArabic,
                    EnglishServiceType = serviceTypeNameEnglish,
                    SendDateTime = DateTime.Now,
                    RequestURL = websiteURL + businessEntityLogic.BuildURL("MainView.html?o=ServiceCatalogueRequestDetails&id=" + ObjectId, activeStep, CurrentUserAccount.UserAccountID)
                };

                // Apply operation-specific messages using the dictionary
                NotificationMessages.ApplyOperationMessages(notificationEntity, operationType, Messages);

                var emailHTML = _applicationUIManager.LoadHTML(notificationTemplate.HTMLTemplate);
                emailHTML = _applicationUIManager.PopulateHTMLData(emailHTML, FormCode, notificationEntity);

                List<string> emailsAddresses = new List<string>();
                List<string> listOtherEmails = notificationTemplate.OtherEmailAddress
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .ToList();

                foreach (var item in listOtherEmails)
                {
                    emailsAddresses.Add(item);
                }

                var notificationContainer = new NotificationContainer
                {
                    Emailto = emailsAddresses,
                    Subject = notificationTemplate.EmailSubject,
                    BodyHTML = emailHTML
                };
                activeStep.notificationContainer = notificationContainer;
            }
        }

        [HttpPost(Name = "ReturnRequest")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
        public IActionResult ReturnRequest(FormContent formContent)
        {

            _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

            using (var businessEntityLogic = new ServiceCatalogueRequestBusinessLogic(_cacheService))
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
                { //Convert to Recap Model.
                    activeStep = workflowEngine.ConvertToWorkflowInstanceModel(formContent, FormCode, activeStep.GetIdentity().ToString(), CurrentUserAccount.UserAccountID) as WorkflowInstanceStep;
                    activeStep.OperationType = "Return_Request";

                    #region Notification

                    NotificationInfo(businessEntityLogic, workflowEngine, activeStep, appForm, activeStep.OperationType);

                    #endregion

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


        [HttpPost(Name = "GetServiceCatalogueRequestStep")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
        public IActionResult GetServiceCatalogueRequestStep(UIRenderContainer uiRenderContainer)
        {
            using (var businessEntityLogic = new ServiceCatalogueRequestBusinessLogic(_cacheService))
            {
                var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId);

                IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                WorkflowInstanceStep workflowInstanceStep = workflowEngine.GetActiveStep(ObjectId);

                if (workflowInstanceStep == null)
                {
                    _uIContent.HTML = "NOT_AUTHORIZED";
                    return Ok(_uIContent);
                }

                _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), FormCode, workflowInstanceStep);

                UIWorkflowInstanceStepBusinessLogic uIWorkflowInstanceStepBusinessLogic = new UIWorkflowInstanceStepBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

                _uIContent.HTML = uIWorkflowInstanceStepBusinessLogic.AdjustFormActionsToEntityStatus(_uIContent.HTML, ObjectsContants.WORKFLOW_STEP_ACTION_FORM, workflowInstanceStep, CurrentUserAccount.UserAccountID);

                return Ok(_uIContent);
            }
        }

        [HttpPost(Name = "GetServiceCatalogueItemByInstance")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
        public IActionResult GetServiceCatalogueItemByInstance(UIRenderContainer uiRenderContainer)
        {
            using (var serviceCatalogueItemBusinessLogic = new ServiceCatalogueItemBusinessLogic(_cacheService))
            {
                var applicationFormComponent = GetFormComponnetById(serviceCatalogueItemBusinessLogic.Context, serviceCatalogueItemBusinessLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId);

                var workflowEngine = new WorkflowEngine(serviceCatalogueItemBusinessLogic.Context, serviceCatalogueItemBusinessLogic.BusinessValidationResults, _cacheService);
                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;

                var serviceCatalogueItem = serviceCatalogueItemBusinessLogic.GetFullBasicDetails(workflowInstance.BusinessEntityID, CurrentUserAccount.UserAccountID) as VW_SERVICE_CATALOGUE_ITEM;

                if (serviceCatalogueItem == null)
                {
                    Dictionary<string, object> additionalData = new Dictionary<string, object>();

                    additionalData.Add("OperationType", "Fetch");
                    serviceCatalogueItem = serviceCatalogueItemBusinessLogic.InitializeNewEntity(CurrentUserAccount.UserAccountID, additionalData) as VW_SERVICE_CATALOGUE_ITEM;
                }

                _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), FormCode, serviceCatalogueItem);

                UIServiceCatalogueItemBusinessLogic uibusinessLogicBaseClass = new UIServiceCatalogueItemBusinessLogic(serviceCatalogueItemBusinessLogic.Context, serviceCatalogueItemBusinessLogic.BusinessValidationResults);
                WorkflowInstanceStep workflowInstanceStep = workflowEngine.GetActiveStep(workflowInstance.WorkflowInstanceID);
                _uIContent.HTML = uibusinessLogicBaseClass.AdjustFormActionsToEntityStatus(_uIContent.HTML, ObjectsContants.SERVICE_CARD_EDIT, workflowInstanceStep, CurrentUserAccount.UserAccountID);

                var serviceItem = serviceCatalogueItemBusinessLogic.Get(workflowInstance.BusinessEntityID, CurrentUserAccount.GetIdentity());
                _uIContent.HTML = uibusinessLogicBaseClass.AdjustFormToPermissions(_uIContent.HTML, workflowInstanceStep, serviceItem, CurrentUserAccount);
                return Ok(_uIContent);
            }
        }

        [HttpPost(Name = "SaveServiceCatalogueItemByInstance")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
        public IActionResult SaveServiceCatalogueItemByInstance(FormContent formContent)
        {
            _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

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

                var workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService); ;
                var workflow = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;

                var baseEntity = businessEntityLogic.ConvertToModel(formContent,
                                                                     ObjectsContants.SERVICE_CARD_EDIT,
                                                                     workflow!.BusinessEntityID.ToString(),
                                                                     CurrentUserAccount.UserAccountID) as ServiceCatalogueItem;
                baseEntity.WorkflowInstanceID = ObjectId;
                baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);


                workflow.BusinessValidationResults.AddRange(baseEntity.BusinessValidationResults);

                PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                      businessEntityLogic,
                      appForm,
                      workflow,
                      formContent.SuccessCallbackFunction!);

                return Ok(_uIContent);
            }

        }

        [HttpPost(Name = "GetServiceCardDetailsByInstance")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
        public IActionResult GetServiceCardDetailsByInstance(UIRenderContainer uiRenderContainer)
        {
            using (var businessEntityLogic = new ServiceDetailBusinessLogic())
            {
                var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId);

                IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;

                BaseEntityList serviceDetails = new BaseEntityList();

                serviceDetails.List = businessEntityLogic.GetAllByServiceItemIDAndDetailCode(workflowInstance.BusinessEntityID, applicationFormComponent.InitializationParameters, CurrentUserAccount.UserAccountID);

                string loadedHtml = _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML);

                UIServiceDetailBusinessLogic uibusinessLogicBaseClass = new UIServiceDetailBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

                // This case Adjust must be before of Popultatring because we have to replace [THE_LOOKUP_VALUE] to get right resource
                loadedHtml = uibusinessLogicBaseClass.AdjustFormContentBasedOnServiceCatalogueItem(loadedHtml,
                                                                                                    workflowInstance.BusinessEntityID,
                                                                                                    applicationFormComponent.InitializationParameters,
                                                                                                    applicationFormComponent.ComponentUniqueID);
                PopulateList(serviceDetails, loadedHtml, uiRenderContainer);
                WorkflowInstanceStep workflowInstanceStep = workflowEngine.GetActiveStep(workflowInstance.WorkflowInstanceID);
                _uIContent.HTML = uibusinessLogicBaseClass.AdjustFormActionsToEntityStatus(_uIContent.HTML, ObjectsContants.SERVICE_CARD_EDIT, workflowInstanceStep, CurrentUserAccount.UserAccountID);

                ServiceCatalogueItemBusinessLogic serviceCatalogueItemBusinessLogic = new ServiceCatalogueItemBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
                var serviceCatalogueItem = serviceCatalogueItemBusinessLogic.Get(workflowInstance.BusinessEntityID, CurrentUserAccount.GetIdentity());
                _uIContent.HTML = uibusinessLogicBaseClass.AdjustFormToPermissions(_uIContent.HTML, workflowInstanceStep, serviceCatalogueItem, CurrentUserAccount);

                return Ok(_uIContent);

            }

        }

        [HttpPost(Name = "PickServiceCatalogueRequest")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
        public IActionResult PickServiceCatalogueRequest(FormContent formContent)
        {
            using (var businessEntityLogic = new ServiceCatalogueRequestBusinessLogic(_cacheService))
            {
                var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

                IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                WorkflowInstanceStep currentStep = new WorkflowInstanceStep();
                if (formContent.ObjectId != null)
                {
                    string stepId = _applicationUIManager.DecryptString(formContent.ObjectId);

                    currentStep = workflowEngine.GetStep(int.Parse(stepId), CurrentUserAccount.UserAccountID);
                }
                else
                {
                    currentStep = workflowEngine.GetActiveStep(ObjectId);
                }
                if (currentStep == null)
                {
                    PrepareUIContentAfterFailure(businessEntityLogic,
                     formContent.FormEncoder,
                     formContent.SuccessCallbackFunction!,
                     ObjectId.ToString());

                    return Ok(_uIContent);

                }

                currentStep.OperationType = "Pick_Step";
                businessEntityLogic.Save(currentStep, CurrentUserAccount.UserAccountID);

                PrepareUIContentAfterSuccess(OnSuccessBehaviour.RedirectToAction,
                             businessEntityLogic,
                             appForm,
                             currentStep,
                             formContent.SuccessCallbackFunction!);
                return Ok(_uIContent);

            }
        }

        [HttpPost(Name = "StartServiceCatalogueRequest")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
        public IActionResult StartServiceCatalogueRequest(FormContent formContent)
        {
            string stepId = _applicationUIManager.DecryptString(formContent.ObjectId);

            using (var businessEntityLogic = new ServiceCatalogueRequestBusinessLogic(_cacheService))
            {
                var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

                IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                var currentStep = workflowEngine.GetStep(int.Parse(stepId), CurrentUserAccount.UserAccountID);
                if (currentStep == null)
                {
                    PrepareUIContentAfterFailure(businessEntityLogic,
                     formContent.FormEncoder,
                     formContent.SuccessCallbackFunction!,
                     stepId);

                    return Ok(_uIContent);

                }

                currentStep.OperationType = "Start_Step";
                businessEntityLogic.Save(currentStep, CurrentUserAccount.UserAccountID);


                PrepareUIContentAfterSuccess(OnSuccessBehaviour.RedirectToAction,
                      businessEntityLogic,
                      appForm,
                      currentStep,
                      formContent.SuccessCallbackFunction!);

                return Ok(_uIContent);

            }
        }

        [HttpPost(Name = "SaveServiceDetailByInstance")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
        public IActionResult SaveServiceDetailByInstance(FormContent formContent)
        {
            _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

            string serviceDetailsId = _applicationUIManager.DecryptString(formContent.ObjectId);

            using (var businessEntityLogic = new ServiceDetailBusinessLogic(_cacheService))
            {
                var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
                var applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, formContent.ComponentContents.FirstOrDefault().ComponentUnqiueId);

                if (_uIContent.ControlsValidations.Count != 0)
                {
                    PrepareUIContentAfterFailure(businessEntityLogic,
                       formContent.FormEncoder,
                       formContent.SuccessCallbackFunction!,
                       serviceDetailsId);

                    return Ok(_uIContent);
                }

                IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;

                var baseEntity =
                    businessEntityLogic.ConvertToModel(formContent, ObjectsContants.SERVICE_CATALOGUE_ITEM_DETAIL, serviceDetailsId.ToString(), CurrentUserAccount.UserAccountID) as ServiceDetail;


                if (baseEntity.IsNew)
                {
                    baseEntity.ServiceCatalogueItemID = workflowInstance.BusinessEntityID;
                }
                string detailType = applicationFormComponent.InitializationParameters;
                formContent.AdditionalData = detailType;

                baseEntity.DetailTypeCode = detailType;
                workflowInstance.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);

                PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                      businessEntityLogic,
                      appForm,
                      workflowInstance,
                      formContent.SuccessCallbackFunction!,
                      applicationFormComponent.ComponentUniqueID);

                _uIContent.ApplicationFormComponentId = applicationFormComponent.ApplicationFormComponentID;

                return Ok(_uIContent);
            }
        }

        [HttpPost(Name = "ToggleServiceDetailSectionDataEntryByInstance")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
        public IActionResult ToggleServiceDetailSectionDataEntryByInstance(FormContent formContent)
        {

            using (var businessEntityLogic = new ServiceCatalogueItemBusinessLogic(_cacheService))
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

                IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;

                var sectionDetailName = formContent.ComponentContents.FirstOrDefault()!
                                                   .ControlContents.FirstOrDefault()!.PropertyName!;
                var exclusionNewValue = bool.Parse(formContent.ComponentContents.FirstOrDefault()!
                                                            .ControlContents.FirstOrDefault()!.Content);

                var baseEntity = businessEntityLogic.Get(workflowInstance.BusinessEntityID,
                                         CurrentUserAccount.CreatedByUserAccountID) as ServiceCatalogueItem;

                if (exclusionNewValue)
                {
                    //Delete 
                    businessEntityLogic.DeleteAllServiceDetailData(workflowInstance.BusinessEntityID,
                                                                   sectionDetailName,
                                                                   CurrentUserAccount.UserAccountID);
                }

                var businessValidationResult = businessEntityLogic.CheckServiceItemDetailSectionDataEntry(workflowInstance.BusinessEntityID,
                                                                                                          exclusionNewValue,
                                                                                                          sectionDetailName,
                                                                                                          CurrentUserAccount.UserAccountID,
                                                                                                          false);

                if (businessValidationResult != null)
                {
                    workflowInstance.BusinessValidationResults.Add(businessValidationResult);
                    PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                      businessEntityLogic,
                      appForm,
                      workflowInstance,
                      formContent.SuccessCallbackFunction!,
                      applicationFormComponent.ComponentUniqueID);

                    _uIContent.ActionControlId = formContent.ActionControlId;
                    return Ok(_uIContent);
                }




                baseEntity = businessEntityLogic.ToggleServiceItemDetailDataEntry(baseEntity!, sectionDetailName, exclusionNewValue);

                baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);

                PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                      businessEntityLogic,
                      appForm,
                      workflowInstance,
                      formContent.SuccessCallbackFunction!,
                      applicationFormComponent.ComponentUniqueID);

                _uIContent.ActionControlId = formContent.ActionControlId;
                return Ok(_uIContent);
            }
        }



        [HttpPost(Name = "RefreshServiceCardDetailsByInstance")]
        public IActionResult RefreshServiceCardDetailsByInstance(UIRenderContainer uiRenderContainer)
        {
            using (var businessEntityLogic = new ServiceDetailBusinessLogic())
            {
                var applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ObjectId);

                IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;

                BaseEntityList serviceDetailsList = new BaseEntityList();

                serviceDetailsList.List = businessEntityLogic.GetAllByServiceItemIDAndDetailCode(workflowInstance.BusinessEntityID, applicationFormComponent.InitializationParameters, CurrentUserAccount.UserAccountID);

                string loadedHtml = _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML);

                UIServiceDetailBusinessLogic uibusinessLogicBaseClass = new UIServiceDetailBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

                // This case Adjust must be before of Popultatring because we have to replace [THE_LOOKUP_VALUE] to get right resource
                loadedHtml = uibusinessLogicBaseClass.AdjustFormContentBasedOnServiceCatalogueItem(loadedHtml,
                                                                                                    workflowInstance.BusinessEntityID,
                                                                                                    applicationFormComponent.InitializationParameters,
                                                                                                    applicationFormComponent.ComponentUniqueID);
                PopulateList(serviceDetailsList,
                            loadedHtml,
                            uiRenderContainer);


                return Ok(_uIContent);
            }
        }

        [HttpPost(Name = "GetServiceInternalRelationsByInstance")]
        public IActionResult GetServiceInternalRelationsByInstance(UIRenderContainer uiRenderContainer)
        {
            using (var businessEntityLogic = new ServiceRelationBusinessLogic())
            {
                var applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, "divServiceInternalRelations");

                IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;

                BaseEntityList serviceInternalRelations = new BaseEntityList();

                serviceInternalRelations.List = businessEntityLogic.GetAllByServiceItemID(workflowInstance.BusinessEntityID, CurrentUserAccount.UserAccountID);

                string loadedHtml = _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML);

                UIServiceRelationBusinessLogic uibusinessLogicBaseClass = new UIServiceRelationBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

                // This case Adjust must be before of Popultatring because we have to replace [THE_LOOKUP_VALUE] to get right resource
                loadedHtml = uibusinessLogicBaseClass.AdjustFormContentBasedOnServiceCatalogueItem(loadedHtml,
                                                                                                    workflowInstance.BusinessEntityID,
                                                                                                    "SERVICE_INTERNAL_RELATIONS",
                                                                                                    applicationFormComponent.ComponentUniqueID);

                PopulateList(serviceInternalRelations,
                            loadedHtml,
                            uiRenderContainer);

                WorkflowInstanceStep workflowInstanceStep = workflowEngine.GetActiveStep(workflowInstance.WorkflowInstanceID);
                _uIContent.HTML = uibusinessLogicBaseClass.AdjustFormActionsToEntityStatus(_uIContent.HTML, ObjectsContants.SERVICE_CARD_EDIT, workflowInstanceStep, CurrentUserAccount.UserAccountID);

                ServiceCatalogueItemBusinessLogic serviceCatalogueItemBusinessLogic = new ServiceCatalogueItemBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
                var serviceCatalogueItem = serviceCatalogueItemBusinessLogic.Get(workflowInstance.BusinessEntityID, CurrentUserAccount.GetIdentity());
                _uIContent.HTML = uibusinessLogicBaseClass.AdjustFormToPermissions(_uIContent.HTML, workflowInstanceStep, serviceCatalogueItem, CurrentUserAccount);

                return Ok(_uIContent);
            }

        }

        [HttpPost(Name = "SaveServiceInternalRelationByInstance")]
        public IActionResult SaveServiceInternalRelationByInstance(FormContent formContent)
        {
            _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

            string serviceInternalRelationId = _applicationUIManager.DecryptString(formContent.ObjectId);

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

                IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;
                //Convert to Recap Model.
                var baseEntity =
                    businessEntityLogic.ConvertToModel(formContent, ObjectsContants.SERVICE_CATALOGUE_ITEM_RELATION, serviceInternalRelationId.ToString(), CurrentUserAccount.UserAccountID) as ServiceRelation;

                //Do Business.
                if (baseEntity.IsNew)
                {
                    baseEntity.ServiceCatalogueItemID = workflowInstance.BusinessEntityID;
                }

                baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);

                PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                     businessEntityLogic,
                     appForm,
                     workflowInstance,
                     formContent.SuccessCallbackFunction!
                     );

                return Ok(_uIContent);
            }

        }

        [HttpPost(Name = "DeleteServiceDetailByInstance")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
        public IActionResult DeleteServiceDetailByInstance(FormContent formContent)
        {
            int serviceDetailsId = int.Parse(_applicationUIManager.DecryptString(formContent.ObjectId));

            BusinessEntitiesFactoryEngine businessEntitiesFactoryEngine = new BusinessEntitiesFactoryEngine();

            using (var businessEntityLogic = businessEntitiesFactoryEngine.GetBusinessEntityFactory(ObjectsContants.SERVICE_CATALOGUE_ITEM_DETAIL, null, null) as BaseBusinessLogic)
            {
                var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

                IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;

                BaseEntity baseEntity = businessEntityLogic.Get(serviceDetailsId, _applicationUIManager.CurrentUserAccount.UserAccountID);

                if (baseEntity == null)
                {
                    PrepareUIContentAfterFailure(businessEntityLogic,
                        formContent.FormEncoder,
                        formContent.SuccessCallbackFunction!);
                    return Ok(_uIContent);
                }

                baseEntity.BusinessValidationResults = businessEntityLogic.Delete(baseEntity, _applicationUIManager.CurrentUserAccount.UserAccountID);

                PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                    businessEntityLogic,
                    appForm,
                    workflowInstance!,
                    formContent.SuccessCallbackFunction!,
                    formContent.ComponentContents!.FirstOrDefault().ComponentUnqiueId);

                return Ok(_uIContent);

            }
        }

        [HttpPost(Name = "DeleteServiceInternalRelationByInstance")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
        public IActionResult DeleteServiceInternalRelationByInstance(FormContent formContent)
        {
            string serviceInternalRelationId = _applicationUIManager.DecryptString(formContent.ObjectId);

            BusinessEntitiesFactoryEngine businessEntitiesFactory = new BusinessEntitiesFactoryEngine();

            using (var businessEntityLogic = businessEntitiesFactory.GetBusinessEntityFactory(ObjectsContants.SERVICE_CATALOGUE_ITEM_RELATION, null, null) as BaseBusinessLogic)
            {
                var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

                IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;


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

                PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                    businessEntityLogic,
                    appForm,
                    workflowInstance!,
                    formContent.SuccessCallbackFunction!);

                return Ok(_uIContent);
            }

        }


        [HttpPost(Name = "GetServiceSupportingDocumentsByInstance")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
        public IActionResult GetServiceSupportingDocumentsByInstance(UIRenderContainer uiRenderContainer)
        {

            using (var businessEntityLogic = new BusinessEntityDocumentBusinessLogic())
            {
                var applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, "divServiceSupportingDocuments");

                BaseEntityList serviceDocuments = new BaseEntityList();
                IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);
                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, _applicationUIManager.CurrentUserAccount.UserAccountID) as WorkflowInstance;

                //var serviceCatalogueBusinessLogic = new ServiceCatalogueItemBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
                //var detailHasData = serviceCatalogueBusinessLogic.GetServiceCatlogueItemDetailExclusionStatus(workflowInstance!.BusinessEntityID, "SUPPORTING_DOCUMENTS");

                serviceDocuments.List = businessEntityLogic.GetAllByBusinessTypeID(workflowInstance.BusinessEntityID, BusinesTypeCodes.SERVICE_CATALOGUE, _applicationUIManager.CurrentUserAccount.UserAccountID);

                string loadedHtml = _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML);
                //string EditHTML = (detailHasData) ? loadedHtml.Replace("[ECLUDED_FROM_CARD_CHECK_VALUE]", "checked") : loadedHtml.Replace("[ECLUDED_FROM_CARD_CHECK_VALUE]", "");

                UIBusinessEntityDocumentBusinessLogic uibusinessLogicBaseClass = new UIBusinessEntityDocumentBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

                // This case Adjust must be before of Popultatring because we have to replace [THE_LOOKUP_VALUE] to get right resource
                loadedHtml = uibusinessLogicBaseClass.AdjustFormContentBasedOnServiceCatalogueItem(loadedHtml,
                                                                                                    workflowInstance.BusinessEntityID,
                                                                                                    "SUPPORTING_DOCUMENTS",
                                                                                                    applicationFormComponent.ComponentUniqueID);
                PopulateList(serviceDocuments, loadedHtml, uiRenderContainer);


                WorkflowInstanceStep workflowInstanceStep = workflowEngine.GetActiveStep(workflowInstance.WorkflowInstanceID);
                _uIContent.HTML = uibusinessLogicBaseClass.AdjustFormActionsToEntityStatus(_uIContent.HTML, ObjectsContants.SERVICE_CARD_EDIT, workflowInstanceStep, CurrentUserAccount.UserAccountID);

                ServiceCatalogueItemBusinessLogic serviceCatalogueItemBusinessLogic = new ServiceCatalogueItemBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
                var serviceCatalogueItem = serviceCatalogueItemBusinessLogic.Get(workflowInstance.BusinessEntityID, CurrentUserAccount.GetIdentity());
                _uIContent.HTML = uibusinessLogicBaseClass.AdjustFormToPermissions(_uIContent.HTML, workflowInstanceStep, serviceCatalogueItem, CurrentUserAccount);
                return Ok(_uIContent);
            }

        }

        [HttpPost(Name = "GetServiceDocuments")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
        public IActionResult GetServiceDocuments(UIRenderContainer uIRenderContainer)
        {
            using (var businessEntityLogic = new SupportingDocumentBusinessLogic())
            {
                BaseEntityList supportingDocuments = new BaseEntityList();
                IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);
                var workflowInstance = workflowEngine.GetWorkflowInstance(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;

                supportingDocuments.List = businessEntityLogic.GetAllByWorkflowDefinitionBusinessTypeID(workflowInstance.WorkflowDefinitionBusinessTypeID, CurrentUserAccount.UserAccountID);
                List<SupportingDocument> supportingDocumentsList = supportingDocuments.List.Cast<SupportingDocument>().ToList();
                List<LookupContainer> documentTypes = new LookupManager(_cacheService).GetAllByLookupCode(CacheServiceHelper.CachedConstants.SUPPORTING_DOCUMENTS);
                string searchText = string.Empty;
                string autoCompleteHTML = string.Empty;
                if (uIRenderContainer.SearchCriterias != null)
                {
                    searchText = GetSearchCriteriaValue<string>(uIRenderContainer.SearchCriterias, ServiceCatalogueSearchCriterias.SERACH_TEXT);

                }
                var supportingDocumentTypeIds = supportingDocumentsList.Select(sd => sd.DocumentTypeID).ToList();

                List<LookupContainer> filteredDocumentTypes = documentTypes
                                                            .Where(dt => supportingDocumentTypeIds.Contains(int.Parse(dt.Value)))
                                                            .ToList();
                foreach (LookupContainer document in filteredDocumentTypes)
                {
                    bool isRequired = supportingDocumentsList.Any(sd => sd.DocumentTypeID == int.Parse(document.Value) && sd.IsRequired);

                    // HTML for exclamation mark icon (only for required documents)
                    string iconHtml = isRequired
                        ? @"<div class=""exclamation-icon me-2""><i class=""bx bx-error-circle text-danger""></i></div>"
                        : ""; // No icon for non-required documents

                    if ((string.IsNullOrWhiteSpace(searchText) ||
                        document.Text.ToLower().IndexOf(searchText) != -1))
                    {

                        autoCompleteHTML = _applicationUIManager.LoadHTML("\\ServiceCatalogue\\DocumentsList.html");
                        autoCompleteHTML = autoCompleteHTML.Replace("[iconHtml]", iconHtml);
                        _uIContent.HTML += _applicationUIManager.PopulateHTMLData(autoCompleteHTML, FormCode, document);
                    }
                }
            }

            _uIContent.SuccessCallbackFunction = uIRenderContainer.SuccessCallbackFunction;

            _uIContent.FormEncoder = uIRenderContainer.FormEncoder;

            return Ok(_uIContent);

        }

        [HttpPost(Name = "SaveServiceDocument")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
        public IActionResult SaveServiceDocument(FormContent formContent)
        {
            _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);
            string serviceDocumentId = _applicationUIManager.DecryptString(formContent.ObjectId);

            using (var businessEntityLogic = new BusinessEntityDocumentBusinessLogic())
            {
                var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

                if (_uIContent.ControlsValidations.Count != 0)
                {
                    PrepareUIContentAfterFailure(businessEntityLogic,
                       formContent.FormEncoder,
                       formContent.SuccessCallbackFunction!,
                       serviceDocumentId);

                    return Ok(_uIContent);
                }

                IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);
                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;

                var baseEntity =
                    businessEntityLogic.ConvertToModel(formContent, CacheServiceHelper.ObjectsContants.BUSINESS_ENTITY_DOCUMENT, serviceDocumentId.ToString(), CurrentUserAccount.UserAccountID);
                if (baseEntity.IsNew)
                {
                    ((BusinessEntityDocument)baseEntity).BusinessEntityID = workflowInstance.BusinessEntityID;
                    ((BusinessEntityDocument)baseEntity).BusinessTypeCode = BusinesTypeCodes.SERVICE_CATALOGUE;
                }
                baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, CurrentUserAccount.UserAccountID);

                PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                    businessEntityLogic,
                    appForm,
                    workflowInstance,
                    formContent.SuccessCallbackFunction,
                    baseEntity.GetIdentity().ToString());
                return Ok(_uIContent);
            }

        }

        [HttpPost(Name = "UploadDocument")]
        public IActionResult UploadDocument(IFormFile uploadedFile)
        {
            // Save the file
            string uploadsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "uploads", "documents");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(uploadedFile.FileName)}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                uploadedFile.CopyTo(fileStream);
            }

            return Ok(new { filePath = filePath });
        }

        [HttpGet(Name = "DownloadBusinessEntityDocument")]
        public IActionResult DownloadBusinessEntityDocument(string documentId)
        {

            // Get the document entity
            using (var businessEntityLogic = new BusinessEntityDocumentBusinessLogic())
            {
                BusinessEntityDocument document = businessEntityLogic.Get(int.Parse(documentId), -1) as BusinessEntityDocument;

                if (document == null || string.IsNullOrEmpty(document.DocumentPath))
                {
                    return NotFound("Document not found");
                }

                // Get file path
                string uploadsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "uploads", "documents");
                string filePath = Path.Combine(uploadsFolder, document.DocumentPath);

                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("File not found");
                }

                // Get file content
                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
                string fileName = Path.GetFileName(document.DocumentPath);

                // Return file
                var provider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
                string contentType;
                if (!provider.TryGetContentType(fileName, out contentType))
                {
                    contentType = "application/octet-stream";
                }

                // ✅ Return the file with proper MIME and file name
                return File(fileBytes, contentType, fileName);
            }
        }


        [HttpPost(Name = "DownloadTrailDocument")]
        public IActionResult DownloadTrailDocument(FormContent formContent)
        {

            // Get the document entity
            using (var businessEntityLogic = new BusinessEntityDocumentBusinessLogic())
            {
                IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                WorkflowInstanceStep? activeStep = workflowEngine.GetStep(int.Parse(_applicationUIManager.DecryptString(formContent.ObjectId)), -1);

                if (activeStep == null || string.IsNullOrEmpty(activeStep.AttachmentFilePath))
                {
                    return NotFound("Document not found");
                }

                // Get file path
                string uploadsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "uploads", "documents");
                string filePath = Path.Combine(uploadsFolder, activeStep.AttachmentFilePath);

                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("File not found");
                }

                // Get file content
                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
                string fileName = Path.GetFileName(activeStep.AttachmentFilePath);

                // Return file
                var provider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
                string contentType;
                if (!provider.TryGetContentType(fileName, out contentType))
                {
                    contentType = "application/octet-stream";
                }

                // ✅ Return the file with proper MIME and file name
                return File(fileBytes, contentType, fileName);
            }
        }


        [HttpPost(Name = "DeleteServiceDocumentByInstance")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.EDIT)]
        public IActionResult DeleteServiceDocumentByInstance(FormContent formContent)
        {
            string serviceInternalRelationId = _applicationUIManager.DecryptString(formContent.ObjectId);

            BusinessEntitiesFactoryEngine businessEntitiesFactory = new BusinessEntitiesFactoryEngine();

            using (var businessEntityLogic = businessEntitiesFactory.GetBusinessEntityFactory(ObjectsContants.BUSINESS_ENTITY_DOCUMENT, null, null) as BaseBusinessLogic)
            {
                var appForm = AuthApplicationForm(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

                IWorkflowEngine workflowEngine = new WorkflowEngine(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, _cacheService);

                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;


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

                PrepareUIContentAfterSuccess(OnSuccessBehaviour.ExecuteJsFunction,
                    businessEntityLogic,
                    appForm,
                    workflowInstance!,
                    formContent.SuccessCallbackFunction!);

                return Ok(_uIContent);
            }

        }

        [HttpPost(Name = "GetServiceComparision")]
        [FeatureAuthorize(ApplicationUIManager.COMMON_BUSINESS_FEATURES.VIEW)]
        public IActionResult GetServiceComparision(UIRenderContainer uiRenderContainer)
        {
            using (var serviceComparisonBusinessLogic = new ServiceComparisonBusinessLogic())
            {
                var applicationFormComponent = GetFormComponnetById(serviceComparisonBusinessLogic.Context, serviceComparisonBusinessLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId);

                var workflowEngine = new WorkflowEngine(serviceComparisonBusinessLogic.Context, serviceComparisonBusinessLogic.BusinessValidationResults, _cacheService);
                var workflowInstance = workflowEngine.GetInstanceById(ObjectId, CurrentUserAccount.UserAccountID) as WorkflowInstance;

                BaseEntityList requestComparisionList = new BaseEntityList();
                requestComparisionList.List = serviceComparisonBusinessLogic.GetByInstanceId(workflowInstance.WorkflowInstanceID, CurrentUserAccount.UserAccountID) as List<BaseEntity>;

                _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), FormCode, requestComparisionList);

                PopulateList(requestComparisionList,
                             _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML),
                             uiRenderContainer,
                             null,
                             null);
                //UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();
                //UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(ObjectsContants.SERVICE_CARD_EDIT, serviceCatalogueItemBusinessLogic.Context, serviceCatalogueItemBusinessLogic.BusinessValidationResults);
                //_uIContent.HTML = uibusinessLogicBaseClass.AdjustFormActionsToEntityStatus(_uIContent.HTML, ObjectsContants.SERVICE_CARD_EDIT, workflowInstance, CurrentUserAccount.UserAccountID);

                return Ok(_uIContent);
            }

        }
    }
}
