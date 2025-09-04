using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.CareerPathManagement;
using EmployeeCoPilot.BusinessLogic.NotificationManagement;
using EmployeeCoPilot.BusinessLogic.ServiceCatalogueManagement;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement.Engine;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.ServiceCatalogueManagement;
using EmployeeCoPilot.DataAccess.DTO;
using EmployeeCoPilot.DataAccess.DTOs;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;
using EmployeeCoPilot.DataAccess.Models.ServiceCatalogue;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using Microsoft.EntityFrameworkCore;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.BusinessLogic.ServiceCatalogueRequestsManagement;

public class ServiceCatalogueRequestBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    private CacheService _cacheService;

    #region Ctors

    public ServiceCatalogueRequestBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public ServiceCatalogueRequestBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults, CacheService cacheService) : base(context, businessValidationResults)
    {
        _cacheService = cacheService;
    }

    public ServiceCatalogueRequestBusinessLogic() : base()
    {

    }

    public ServiceCatalogueRequestBusinessLogic(CacheService cacheService) : base()
    {
        _cacheService = cacheService;
    }

    #endregion

    #region Business Logic methods
    public List<BaseEntity> GetAssignedPendingServiceCatalogueRequestsList(ServiceCatalogueRequestsAdvanceSearchCriteria searchCriteria, out int TotalRecordsCount)
    {

        searchCriteria.RequestScope = WorkflowInstanceRequestScope.USER_REQUESTS;
        searchCriteria.OwnerUserAccountID = searchCriteria.CurrentLoggedInUserID;


        searchCriteria.RequestStatus = WorkflowInstanceRequestStatus.IN_PROGRESS;


        ServiceCatalogueItemDataAccess entityDataAccess = new ServiceCatalogueItemDataAccess(Context);

        return entityDataAccess.GetRequests(searchCriteria, out TotalRecordsCount);
    }

    public List<BaseEntity> GetAssignedNotStartedServiceCatalogueRequestsList(ServiceCatalogueRequestsAdvanceSearchCriteria searchCriteria,
        out int TotalRecordsCount)
    {


        searchCriteria.RequestScope = WorkflowInstanceRequestScope.USER_REQUESTS;
        searchCriteria.OwnerUserAccountID = searchCriteria.CurrentLoggedInUserID;


        searchCriteria.RequestStatus = WorkflowInstanceRequestStatus.PENDING;

        ServiceCatalogueItemDataAccess entityDataAccess = new ServiceCatalogueItemDataAccess(Context);

        return entityDataAccess.GetRequests(searchCriteria, out TotalRecordsCount);
    }

    public List<BaseEntity> GetInQueueServiceCatalogueRequestsList(ServiceCatalogueRequestsAdvanceSearchCriteria searchCriteria,
        out int TotalRecordsCount)
    {


        searchCriteria.RequestScope = WorkflowInstanceRequestScope.ALL_REQUESTS;
        //searchCriteria.OwnerUserAccountID = searchCriteria.CurrentLoggedInUserID;


        searchCriteria.RequestStatus = WorkflowInstanceRequestStatus.QUEUED;

        ServiceCatalogueItemDataAccess entityDataAccess = new ServiceCatalogueItemDataAccess(Context);

        return entityDataAccess.GetRequests(searchCriteria, out TotalRecordsCount);
    }

    public BaseEntity GetServiceCatalogueItemByWorkflowInstance(int workflowInstanceID, int operatingUserAccountId)
    {
        var workflowInstanceBusinessLogic = new WorkflowEngine(Context, BusinessValidationResults, _cacheService);
        var workflowInstance = workflowInstanceBusinessLogic.GetInstanceById(workflowInstanceID, operatingUserAccountId) as WorkflowInstance;
        if (workflowInstance != null)
        {

            var serviceCatalogueItemBusinessLogic = new ServiceCatalogueItemBusinessLogic(Context, BusinessValidationResults);
            return serviceCatalogueItemBusinessLogic.GetFullBasicDetails(workflowInstance.BusinessEntityID, operatingUserAccountId);
        }
        return null;
    }

    #endregion

    #region override Methods
    public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer,
        int operatingUserAccountId)
    {
        if (formInitContainer.FormCode == CacheServiceHelper.ObjectsContants.SERVICE_CATALOGUE_REQUEST_LIST)
        {
            BaseEntityList serviceCatalogueRequestsList = new BaseEntityList();
            serviceCatalogueRequestsList.List = new List<BaseEntity>();
            return serviceCatalogueRequestsList;
        }
        else if (formInitContainer.FormCode == CacheServiceHelper.ObjectsContants.SERVICE_CATALOGUE_REQUEST_DETAILS)
        {
            IWorkflowEngine workflowEngine = new WorkflowEngine(Context, BusinessValidationResults, _cacheService);
            var baseEntity = workflowEngine.GetActiveStep(int.Parse(formInitContainer.ObjectID));
            if (baseEntity != null)
            {
                return baseEntity;
            }
            else
            {
                return null;
            }
        }
        else
            return null;
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        IWorkflowEngine workflowEngine = new WorkflowEngine(Context, BusinessValidationResults, _cacheService);
        var workflowInstanceStep = entity as WorkflowInstanceStep;
        var workflowInstance = workflowEngine.GetInstanceById(workflowInstanceStep.WorkflowInstanceID, operatingUserAccountId) as WorkflowInstance;
        var organizationDepartmentBusinessLogic = new OrganizationDepartmentBusinessLogic(Context, BusinessValidationResults);

        switch (workflowInstanceStep.OperationType)
        {

            case "Send_Request":

                var serviceCatalogueItemBusinessLogic = new ServiceCatalogueItemBusinessLogic(Context, BusinessValidationResults, _cacheService);
                var serviceCatalogueItem = serviceCatalogueItemBusinessLogic.Get(workflowInstance.BusinessEntityID, operatingUserAccountId) as ServiceCatalogueItem;
                var department = organizationDepartmentBusinessLogic.Get(serviceCatalogueItem.BusinessOwnerID, operatingUserAccountId) as OrganizationDepartment;

                MoveForwardWorkflowContainer sendRequestWorkflowContainer = new MoveForwardWorkflowContainer
                {
                    InstanceId = workflowInstanceStep.WorkflowInstanceID,
                    CurrentStepId = workflowInstanceStep.WorkflowInstanceStepID,
                    ActionCode = WorkflowStepActionCodes.Submit,
                    Comment = workflowInstanceStep.StepComment,
                    AttachmentPath = workflowInstanceStep.AttachmentFilePath,
                    OwnerUserAccountID = department != null ? department.ManagerUserID : null,
                    InheritOwnerFromWorkflowOnLastStep = false,
                };

                var savedWorkflowInstance = workflowEngine.MoveForward(sendRequestWorkflowContainer, operatingUserAccountId);

                #region Notification



                if (workflowInstanceStep.notificationContainer != null)
                {
                    string? operationType = null;
                    if (savedWorkflowInstance.CompletedDate is not null)
                    {
                        operationType = "Final_Approval";
                    }
                    else
                    {
                        operationType = "Send_Request";
                    }
                    GetRelatedUsersEmailsToSendNotifications(operatingUserAccountId, (WorkflowEngine)workflowEngine, savedWorkflowInstance, workflowInstanceStep, sendRequestWorkflowContainer, department, operationType);
                }

                #endregion

                if (savedWorkflowInstance.CompletedDate is not null)
                {
                    serviceCatalogueItem = serviceCatalogueItemBusinessLogic.UpdateVersion(serviceCatalogueItem as ServiceCatalogueItem, operatingUserAccountId);
                }
                var oldService = Context.ServiceCatalogueItems
                                  .Include(s => s.ServiceDetails)
                                  .Include(s => s.ServiceRelations)
                                  .AsNoTracking()
                                  .Where(s => s.ServiceCode == serviceCatalogueItem.ServiceCode && s.IsActive)
                                  .OrderByDescending(s => s.Version)
                                  .FirstOrDefault();
                if (oldService != null)
                {
                    CompareServiceItemsAndInsertDifferences(workflowInstanceStep.WorkflowInstanceID, oldService.GetIdentity(), serviceCatalogueItem.GetIdentity(), operatingUserAccountId);

                }
                break;
            case "Return_Request":

                MoveForwardWorkflowContainer returnRequestWorkflowContainer = new MoveForwardWorkflowContainer
                {
                    InstanceId = workflowInstanceStep.WorkflowInstanceID,
                    CurrentStepId = workflowInstanceStep.WorkflowInstanceStepID,
                    ActionCode = WorkflowStepActionCodes.Return,
                    Comment = workflowInstanceStep.StepComment,
                    AttachmentPath = workflowInstanceStep.AttachmentFilePath,
                    OwnerUserAccountID = null,
                    InheritOwnerFromWorkflowOnLastStep = false,
                };

                var serviceCatalogueItemBusinessLogic1 = new ServiceCatalogueItemBusinessLogic(Context, BusinessValidationResults, _cacheService);
                var serviceCatalogueItem1 = serviceCatalogueItemBusinessLogic1.Get(workflowInstance.BusinessEntityID, operatingUserAccountId) as ServiceCatalogueItem;
                var returnDepartment = organizationDepartmentBusinessLogic.Get(serviceCatalogueItem1.BusinessOwnerID, operatingUserAccountId) as OrganizationDepartment;
                var oldService1 = Context.ServiceCatalogueItems
                                  .Include(s => s.ServiceDetails)
                                  .Include(s => s.ServiceRelations)
                                  .AsNoTracking()
                                  .Where(s => s.ServiceCode == serviceCatalogueItem1.ServiceCode && s.IsActive)
                                  .OrderByDescending(s => s.Version)
                                  .FirstOrDefault(); // TODO: Rihab Move this to DA
                if (oldService1 != null)
                {
                    CompareServiceItemsAndInsertDifferences(workflowInstanceStep.WorkflowInstanceID, oldService1.GetIdentity(), serviceCatalogueItem1.GetIdentity(), operatingUserAccountId);

                }
                var stepComments = workflowEngine.GetWorkflowInstanceStepComments(workflowInstanceStep.WorkflowInstanceStepID, operatingUserAccountId);
                if (stepComments.Count > 0)
                {
                    UserInSystemRoleBusinessLogic userInSystemRoleBusinessLogic = new UserInSystemRoleBusinessLogic(Context, BusinessValidationResults);

                    List<BaseEntity> userRoles = userInSystemRoleBusinessLogic.GetRolesByUserAccountId((int)workflowInstance.CreatedByUserAccountID, operatingUserAccountId);

                    if (!userInSystemRoleBusinessLogic.UserHasRole(userRoles, ServiceCardWorkflowDefinitionStarterCodes.SERVICE_PIONEER, operatingUserAccountId))
                    {
                        returnRequestWorkflowContainer.InheritOwnerFromWorkflowOnLastStep = true;
                    }
                    workflowEngine.MoveForward(returnRequestWorkflowContainer, operatingUserAccountId);

                    #region Notification

                    if (workflowInstanceStep.notificationContainer != null)
                    {

                        GetRelatedUsersEmailsToSendNotifications(operatingUserAccountId, (WorkflowEngine)workflowEngine, workflowInstance, workflowInstanceStep, returnRequestWorkflowContainer, returnDepartment);
                    }

                    #endregion
                }
                else
                {
                    entity.BusinessValidationResults.Add(new BusinessValidationResult
                    {
                        ValidationType = ValidationResultType.Error,
                        ValidationCode = "REQUIRED_NOTES",
                        LocalizedNeeded = true,
                        ValidationText = "الرجاء ادخال الملاحظات قبل الاعادة"
                    });

                }
                break;
            case "Pick_Step":
                workflowEngine.PickStep(workflowInstanceStep.WorkflowInstanceStepID, operatingUserAccountId);
                break;
            case "Start_Step":
                workflowEngine.StartWorkingOnStep(workflowInstanceStep.WorkflowInstanceStepID, operatingUserAccountId);
                break;
            case "Cancel_Workflow":


                workflowEngine.CancelWorkflow(workflowInstanceStep.WorkflowInstanceID, operatingUserAccountId);

                var CancelserviceCatalogueItemBusinessLogic = new ServiceCatalogueItemBusinessLogic(Context, BusinessValidationResults, _cacheService);
                var CancelserviceCatalogueItem = CancelserviceCatalogueItemBusinessLogic.Get(workflowInstance.BusinessEntityID, operatingUserAccountId) as ServiceCatalogueItem;
                var CancelsDepartment = organizationDepartmentBusinessLogic.Get(CancelserviceCatalogueItem.BusinessOwnerID, operatingUserAccountId) as OrganizationDepartment;

                #region Notification

                if (workflowInstanceStep.notificationContainer != null)
                {

                    GetRelatedUsersEmailsToSendNotifications(operatingUserAccountId, (WorkflowEngine)workflowEngine, workflowInstance, workflowInstanceStep, null, CancelsDepartment, "Cancel_Workflow");
                }

                #endregion
                break;
        }
        return entity;
    }

    public override List<BusinessValidationResult> ValidateBeforeSave(BaseEntity entity, int operatingUserAccountId)
    {
        var workflowInstanceStep = entity as WorkflowInstanceStep;
        var businessValidationResult = new List<BusinessValidationResult>();
        IWorkflowEngine workflowEngine = new WorkflowEngine(Context, BusinessValidationResults, _cacheService);

        switch (workflowInstanceStep.OperationType)
        {
            case "Send_Request":
                var workflowInstance = workflowEngine.GetInstanceById(workflowInstanceStep.WorkflowInstanceID, operatingUserAccountId) as WorkflowInstance;

                var serviceCatalogueItemBusinessLogic = new ServiceCatalogueItemBusinessLogic(Context, BusinessValidationResults, _cacheService);
                var serviceCatalogueItem = serviceCatalogueItemBusinessLogic.Get(workflowInstance.BusinessEntityID, operatingUserAccountId) as ServiceCatalogueItem;

                businessValidationResult.AddRange(serviceCatalogueItemBusinessLogic.ValidateServiceCatalogueDetailsData(serviceCatalogueItem, operatingUserAccountId));
                BusinessValidationResult? validationResult = this.ValidateComments_CheckedList(workflowInstanceStep, workflowEngine);
                if (validationResult != null)
                {

                    businessValidationResult.Add(validationResult);
                }
                break;
            case "Final_Approval":
                BusinessValidationResult? validationResultToApprove = this.ValidateComments_CheckedList(workflowInstanceStep, workflowEngine);
                if (validationResultToApprove != null)
                {

                    businessValidationResult.Add(validationResultToApprove);
                }
                break;
            case "Return_Request":
                BusinessValidationResult? validationResultToReturn = this.ValidateComments_CheckedList(workflowInstanceStep, workflowEngine);
                if (validationResultToReturn != null)
                {

                    businessValidationResult.Add(validationResultToReturn);
                }
                var returnStepComments = workflowEngine.GetWorkflowInstanceStepComments(workflowInstanceStep.WorkflowInstanceStepID, operatingUserAccountId);
                if (returnStepComments.Count == 0)
                {
                    businessValidationResult.Add(new BusinessValidationResult
                    {
                        ValidationType = ValidationResultType.Error,
                        ValidationCode = "ERROR_CANCELD_WORKFLOW_STEP_NOTE_REQUIRED",
                        LocalizedNeeded = true,
                        ValidationText = "حقل الملاحظات إلزامي، الرجاء إدخال سبب الإلغاء.",
                    });
                }
                break;
            case "Cancel_Workflow":
                var cancelStepComments = workflowEngine.GetWorkflowInstanceStepComments(workflowInstanceStep.WorkflowInstanceStepID, operatingUserAccountId);
                if (cancelStepComments.Count == 0)
                {
                    businessValidationResult.Add(new BusinessValidationResult
                    {
                        ValidationType = ValidationResultType.Error,
                        ValidationCode = "ERROR_CANCELD_WORKFLOW_STEP_NOTE_REQUIRED",
                        LocalizedNeeded = true,
                        ValidationText = "حقل الملاحظات إلزامي، الرجاء إدخال سبب الإلغاء.",
                    });
                }
                break;
        }
        return businessValidationResult;
    }

    public override string BuildURL(string successURL, BaseEntity baseEntity, int operatingUserAccountId)
    {
        WorkflowInstanceStep step = baseEntity as WorkflowInstanceStep;

        if (baseEntity != null)
        {
            successURL = successURL.Replace("{ObjectID}", step.WorkflowInstanceID.ToString());
        }

        return successURL;
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new ServiceCatalogueItem();
    }
    #endregion

    #region Validation 
    private BusinessValidationResult? ValidateComments_CheckedList(WorkflowInstanceStep workflowInstanceStep, IWorkflowEngine workflowEngine)
    {

        var prestep = workflowEngine.GetLastCompletedStepByInstanceId(workflowInstanceStep.WorkflowInstanceID, -1) as WorkflowInstanceStep;
        if (prestep == null)
        {

            return null;
        }
        var stepComments = workflowEngine.GetWorkflowInstanceStepComments(prestep.GetIdentity(), -1);
        foreach (WorkflowInstanceStepComment item in stepComments)
        {
            if (!item.IsDone)
            {
                return new BusinessValidationResult
                {
                    ValidationType = ValidationResultType.Error,
                    ValidationCode = "NOTES_NOT_CHECKED",
                    LocalizedNeeded = true,
                    ValidationText = "الرجاء تحديد كل الملاحظات السابقة"
                };
            }
        }
        return null;
    }
    #endregion

    #region Private Methods 

    private void GetRelatedUsersEmailsToSendNotifications(int operatingUserAccountId, WorkflowEngine workflowEngine, WorkflowInstance workflowInstance, WorkflowInstanceStep workflowInstanceStep, MoveForwardWorkflowContainer? sendRequestWorkflowContainer = null, OrganizationDepartment? organizationDepartment = null, string? operation = null)
    {
        UserAccountBusinessLogic userAccountBusinessLogic = new UserAccountBusinessLogic(Context, BusinessValidationResults);
        UserInSystemRoleBusinessLogic userInSystemRoleBusinessLogic = new UserInSystemRoleBusinessLogic(Context, BusinessValidationResults);
        WorkflowDefinitionStepBusinessLogic workflowDefinitionStep = new WorkflowDefinitionStepBusinessLogic(Context, BusinessValidationResults);

        List<BaseEntity> usersWithRole = userInSystemRoleBusinessLogic.GetAllUsersByRole(ServiceCardWorkflowDefinitionStarterCodes.SERVICE_PIONEER, operatingUserAccountId);
        foreach (UserAccount user in usersWithRole)
        {
            workflowInstanceStep.notificationContainer.Emailto.Add(user.Email);
        }
        if (sendRequestWorkflowContainer != null && sendRequestWorkflowContainer.OwnerUserAccountID != null)
        {

            workflowInstanceStep.notificationContainer.Emailto.Add(((UserAccount)userAccountBusinessLogic.Get((int)sendRequestWorkflowContainer.OwnerUserAccountID, -1)).Email);
        }
        var workflowDefinition = workflowDefinitionStep.Get(workflowInstanceStep.WorkflowDefinitionStepID, operatingUserAccountId) as WorkflowDefinitionStep;
        var sortorder = workflowEngine.GetStageSortOrderByStageId(workflowDefinition.WorkflowDefinitionStageID, operatingUserAccountId);
        string defenitionCode = workflowEngine.GetWorkflowDefinitionById(workflowDefinition.WorkflowDefinitionID, operatingUserAccountId);
        if ((sortorder == 1 || sortorder == 3) && (defenitionCode == WorkflowDefinitionCode.MODIFY_SERVICE_PIONEER || defenitionCode == WorkflowDefinitionCode.NEW_SERVICE_PIONEER))
        {
            if (organizationDepartment != null)
            {

                foreach (UserAccount item in userAccountBusinessLogic.GetAllByDepartmentId(organizationDepartment.OrganizationDepartmentID, operatingUserAccountId))
                {
                    workflowInstanceStep.notificationContainer.Emailto.Add(item.Email);
                }
            }
        }
        if (operation == "Final_Approval" || operation == "Cancel_Workflow")
        {
            if (organizationDepartment != null)
            {

                foreach (UserAccount item in userAccountBusinessLogic.GetAllByDepartmentId(organizationDepartment.OrganizationDepartmentID, operatingUserAccountId))
                {
                    workflowInstanceStep.notificationContainer.Emailto.Add(item.Email);
                }
                workflowInstanceStep.notificationContainer.Emailto.Add(((UserAccount)userAccountBusinessLogic.Get(organizationDepartment.ManagerUserID, -1)).Email);
            }
        }

        workflowInstanceStep.notificationContainer.Emailto.Add(((UserAccount)userAccountBusinessLogic.Get(workflowInstance.CreatedByUserAccountID, -1)).Email);

        foreach (string userEmail in workflowInstanceStep.notificationContainer.Emailto.Distinct())
        {
            NotificationQueueBusinessLogic notificationQueueBusinessLogic = new NotificationQueueBusinessLogic(Context, BusinessValidationResults);
            NotificationQueue notificationQueue = new NotificationQueue
            {
                EmailTo = userEmail,
                BodyHTML = workflowInstanceStep.notificationContainer.BodyHTML,
                Subject = workflowInstanceStep.notificationContainer.Subject,
                Status = "Pending"
            };

            notificationQueueBusinessLogic.ValidateAndPerformSave(notificationQueue, operatingUserAccountId);
        }

    }

    #endregion

    #region Compare methods
    private void CompareServiceItemsAndInsertDifferences(
                                                        int workflowInstanceId,
                                                        int oldServiceId,
                                                        int newServiceId,
                                                        int userId)
    {
        var oldService = Context.ServiceCatalogueItems
            .Include(x => x.ServiceDetails)
            .Include(x => x.ServiceRelations)
            .FirstOrDefault(s => s.ServiceCatalogueItemID == oldServiceId);

        var newService = Context.ServiceCatalogueItems
            .Include(x => x.ServiceDetails)
            .Include(x => x.ServiceRelations)
            .FirstOrDefault(s => s.ServiceCatalogueItemID == newServiceId);

        // 🧹 Step 1: Delete previous comparison records for this workflow and service
        var comparisonsToDelete = Context.ServiceComparison
            .Where(c => c.WorkflowInstanceID == workflowInstanceId && c.ServiceCatalogueItemID == newServiceId);

        Context.ServiceComparison.RemoveRange(comparisonsToDelete);
        Context.SaveChanges();

        var comparisons = new List<ServiceComparison>();

        // Compare main entity
        CompareEntityProperties(oldService, newService, workflowInstanceId, newServiceId, userId, comparisons);

        // Compare ServiceDetails
        CompareDetailLists(oldService.ServiceDetails.ToList(), newService.ServiceDetails.ToList(), workflowInstanceId, newServiceId, userId, comparisons);

        // Compare ServiceRelations
        CompareRelationLists(oldService.ServiceRelations.ToList(), newService.ServiceRelations.ToList(), workflowInstanceId, newServiceId, userId, comparisons);

        // Save all differences
        Context.ServiceComparison.AddRange(comparisons);
        Context.SaveChanges();
    }
    private void CompareEntityProperties(object oldEntity, object newEntity,
                                          int workflowInstanceId, int newServiceId, int userId,
                                          List<ServiceComparison> results)
    {
        var properties = oldEntity.GetType().GetProperties();

        var excludedProperties = new HashSet<string>
    {
        "ServiceCatalogueItemID",
        "CreatedByUserAccountID",
        "CreationDate",
        "ModifiedByUserAccountID",
        "ModificationDate",
        "IsNew",
        "Version",
        "IsActive",
        "ExcludeRelations",
        "ExcludeInternalRelations",
        "ExcludePartners",
        "ExcludeBeneficiaries",
        "ExcludeProcedures",
        "ExcludeFees",
        "ExcludePaymentMethods",
        "ExcludeDeliveryChannels",
        "ExcludeOutputs",
        "ExcludeIndividualRequirments",
        "ExcludeCompanyRequirments",
        "ExcludeTermsAndConditions",
        "ExcludeSupportedDocuments",
        "ActivationDate",
        "WorkflowInstanceID",
        "ServiceDetailID",
        "ServiceRelationID",
        "Note"
        // Not mapped
        // Add any more to skip comparison
    };
        foreach (var prop in properties)
        {
            if (excludedProperties.Contains(prop.Name) || !prop.CanRead) continue;

            var oldVal = prop.GetValue(oldEntity)?.ToString();
            var newVal = prop.GetValue(newEntity)?.ToString();
            #region  Get Text Values
            if (prop.Name == "ClassificationID")
            {
                var value = new LookupManager(_cacheService).GetAllByLookupCode(CacheServiceHelper.CachedConstants.SERVICE_CLASSIFICATIONS);
                oldVal = value.Find(r => r.Value == oldVal.ToString()).Text;
                newVal = value.Find(r => r.Value == newVal.ToString()).Text;

            }
            else if (prop.Name == "BaseServiceID")
            {
                var value = new LookupManager(_cacheService).GetAllByLookupCode(CacheServiceHelper.CachedConstants.BASE_SERVICES);
                oldVal = value.Find(r => r.Value == oldVal.ToString()).Text;
                newVal = value.Find(r => r.Value == newVal.ToString()).Text;

            }
            else if (prop.Name == "BusinessOwnerID")
            {
                var value = new LookupManager(_cacheService).GetAllByLookupCode(CacheServiceHelper.CachedConstants.BUSINESS_OWNERS);
                oldVal = value.Find(r => r.Value == oldVal.ToString()).Text;
                newVal = value.Find(r => r.Value == newVal.ToString()).Text;

            }
            else if (prop.Name == "TypeID")
            {
                var value = new LookupManager(_cacheService).GetAllByLookupCode(CacheServiceHelper.CachedConstants.SERVICE_TYPES);
                oldVal = value.Find(r => r.Value == oldVal.ToString()).Text;
                newVal = value.Find(r => r.Value == newVal.ToString()).Text;

            }
            else if (prop.Name == "PackegeID")
            {
                var value = new LookupManager(_cacheService).GetAllByLookupCode(CacheServiceHelper.CachedConstants.SERVICE_PACKAGES);
                oldVal = value.Find(r => r.Value == oldVal.ToString()).Text;
                newVal = value.Find(r => r.Value == newVal.ToString()).Text;

            }
            else if (prop.Name == "ModeID")
            {
                var value = new LookupManager(_cacheService).GetAllByLookupCode(CacheServiceHelper.CachedConstants.SERVICE_MODES);
                oldVal = value.Find(r => r.Value == oldVal.ToString()).Text;
                newVal = value.Find(r => r.Value == newVal.ToString()).Text;

            }
            else if (prop.Name == "AvgProcessingTimeID")
            {
                var value = new LookupManager(_cacheService).GetAllByLookupCode(CacheServiceHelper.CachedConstants.SERVICE_AVGPROCESSINGTIMES);
                oldVal = value.Find(r => r.Value == oldVal.ToString()).Text;
                newVal = value.Find(r => r.Value == newVal.ToString()).Text;

            }
            else if (prop.Name == "ServingTimeID")
            {
                var value = new LookupManager(_cacheService).GetAllByLookupCode(CacheServiceHelper.CachedConstants.SERVICE_SERVING_TIMES);
                oldVal = value.Find(r => r.Value == oldVal.ToString()).Text;
                newVal = value.Find(r => r.Value == newVal.ToString()).Text;

            }

            #endregion
            if (oldVal != newVal)
            {
                results.Add(new ServiceComparison
                {
                    WorkflowInstanceID = workflowInstanceId,
                    ServiceCatalogueItemID = newServiceId,
                    PropertyName = prop.Name,
                    Action = "Modified",
                    OldValue = oldVal,
                    NewValue = newVal,
                    ComparisonDate = DateTime.Now,
                    CreatedByUserAccountID = userId,
                    CreationDate = DateTime.Now,
                    ModifiedByUserAccountID = userId,
                    ModificationDate = DateTime.Now
                });
            }
        }
    }
    private void CompareRelationLists(List<ServiceRelation> oldList, List<ServiceRelation> newList,
                                     int workflowInstanceId, int newServiceId, int userId,
                                     List<ServiceComparison> results)
    {
        var matchedOldItems = new HashSet<ServiceRelation>();

        if (newList.Count() == 0 && oldList.Count() == 0)
        {
            return;
        }

        ServiceCatalogueItemBusinessLogic serviceCatalogueItemBusinessLogic = new ServiceCatalogueItemBusinessLogic(Context, BusinessValidationResults);

        List<LookupContainer> lookupValues = serviceCatalogueItemBusinessLogic.GetAllServices();


        foreach (var newRelation in newList)
        {
            var oldRelation = oldList.FirstOrDefault(x =>
                x.RelatedServiceCatalogueItemID == newRelation.RelatedServiceCatalogueItemID);

            var newLookupText = lookupValues.FirstOrDefault(r => r.Value == newRelation.RelatedServiceCatalogueItemID.ToString())?.Text;
            string newValueCombined = $"{newLookupText}";// | {newRelation.Note}";

            if (oldRelation == null)
            {
                // New relation
                results.Add(new ServiceComparison
                {
                    WorkflowInstanceID = workflowInstanceId,
                    ServiceCatalogueItemID = newServiceId,
                    PropertyName = "ServiceRelation",
                    Action = "Added",
                    OldValue = null,
                    NewValue = newValueCombined,
                    ComparisonDate = DateTime.Now,
                    CreatedByUserAccountID = userId,
                    CreationDate = DateTime.Now,
                    ModifiedByUserAccountID = userId,
                    ModificationDate = DateTime.Now
                });
            }
            else
            {
                matchedOldItems.Add(oldRelation);

                // If only the Note changed, treat it as Modified
                if ((oldRelation.Note ?? "").Trim() != (newRelation.Note ?? "").Trim())
                {
                    var oldLookupText = lookupValues.FirstOrDefault(r => r.Value == oldRelation.RelatedServiceCatalogueItemID.ToString())?.Text;

                    string oldValueCombined = $"{oldLookupText}";// | {oldRelation.Note}";

                    results.Add(new ServiceComparison
                    {
                        WorkflowInstanceID = workflowInstanceId,
                        ServiceCatalogueItemID = newServiceId,
                        PropertyName = "ServiceRelation",
                        Action = "Modified",
                        OldValue = oldValueCombined,
                        NewValue = newValueCombined,
                        ComparisonDate = DateTime.Now,
                        CreatedByUserAccountID = userId,
                        CreationDate = DateTime.Now,
                        ModifiedByUserAccountID = userId,
                        ModificationDate = DateTime.Now
                    });
                }
            }
        }

        // Handle removed relations
        foreach (var oldRelation in oldList)
        {
            if (matchedOldItems.Contains(oldRelation))
                continue;

            var oldLookupText = lookupValues.FirstOrDefault(r => r.Value == oldRelation.RelatedServiceCatalogueItemID.ToString())?.Text;

            string oldValueCombined = $"{oldLookupText}";// | {oldRelation.Note}";

            results.Add(new ServiceComparison
            {
                WorkflowInstanceID = workflowInstanceId,
                ServiceCatalogueItemID = newServiceId,
                PropertyName = "ServiceRelation",
                Action = "Deleted",
                OldValue = oldValueCombined,
                NewValue = null,
                ComparisonDate = DateTime.Now,
                CreatedByUserAccountID = userId,
                CreationDate = DateTime.Now,
                ModifiedByUserAccountID = userId,
                ModificationDate = DateTime.Now
            });
        }
    }

    private void CompareDetailLists(List<ServiceDetail> oldList, List<ServiceDetail> newList,
                                    int workflowInstanceId, int newServiceId, int userId,
                                    List<ServiceComparison> results)
    {
        var matchedOldItems = new HashSet<ServiceDetail>();

        foreach (var newDetail in newList)
        {
            var oldDetail = oldList.FirstOrDefault(x =>
                x.DetailTypeCode == newDetail.DetailTypeCode &&
                x.ServiceDetailTypeID == newDetail.ServiceDetailTypeID);

            var lookupValues = new LookupManager(_cacheService).GetAllByLookupCode(newDetail.DetailTypeCode);
            var newLookupText = lookupValues.FirstOrDefault(r => r.Value == newDetail.ServiceDetailTypeID.ToString())?.Text;
            string newValueCombined = $"{newLookupText}";// |{newDetail.ServiceDetailTypeID} |  {newDetail.ServiceDetailDescriptionArabic} | {newDetail.ServiceDetailDescriptionEnglish}";

            if (oldDetail == null)
            {
                results.Add(new ServiceComparison
                {
                    WorkflowInstanceID = workflowInstanceId,
                    ServiceCatalogueItemID = newServiceId,
                    PropertyName = $"ServiceDetail_{newDetail.DetailTypeCode}",
                    Action = "Added",
                    OldValue = null,
                    NewValue = newValueCombined,
                    ComparisonDate = DateTime.Now,
                    CreatedByUserAccountID = userId,
                    CreationDate = DateTime.Now,
                    ModifiedByUserAccountID = userId,
                    ModificationDate = DateTime.Now
                });
            }
            else
            {
                matchedOldItems.Add(oldDetail);

                // Check if anything actually changed
                bool typeChanged = oldDetail.ServiceDetailTypeID != newDetail.ServiceDetailTypeID;
                bool arabicChanged = (oldDetail.ServiceDetailDescriptionArabic ?? "").Trim() != (newDetail.ServiceDetailDescriptionArabic ?? "").Trim();
                bool englishChanged = (oldDetail.ServiceDetailDescriptionEnglish ?? "").Trim() != (newDetail.ServiceDetailDescriptionEnglish ?? "").Trim();

                if (typeChanged || arabicChanged || englishChanged)
                {
                    var oldLookupText = lookupValues.FirstOrDefault(r => r.Value == oldDetail.ServiceDetailTypeID.ToString())?.Text;
                    string oldValueCombined = $"{oldLookupText}";// |{oldDetail.ServiceDetailTypeID} |  {oldDetail.ServiceDetailDescriptionArabic} | {oldDetail.ServiceDetailDescriptionEnglish}";

                    results.Add(new ServiceComparison
                    {
                        WorkflowInstanceID = workflowInstanceId,
                        ServiceCatalogueItemID = newServiceId,
                        PropertyName = $"ServiceDetail_{newDetail.DetailTypeCode}",
                        Action = "Modified",
                        OldValue = oldValueCombined,
                        NewValue = newValueCombined,
                        ComparisonDate = DateTime.Now,
                        CreatedByUserAccountID = userId,
                        CreationDate = DateTime.Now,
                        ModifiedByUserAccountID = userId,
                        ModificationDate = DateTime.Now
                    });
                }
            }
        }

        // Handle removed items
        foreach (var oldDetail in oldList)
        {
            if (matchedOldItems.Contains(oldDetail))
                continue;

            var lookupValues = new LookupManager(_cacheService).GetAllByLookupCode(oldDetail.DetailTypeCode);
            var oldLookupText = lookupValues.FirstOrDefault(r => r.Value == oldDetail.ServiceDetailTypeID.ToString())?.Text;
            string oldValueCombined = $"{oldLookupText}";// |{oldDetail.ServiceDetailTypeID} |  {oldDetail.ServiceDetailDescriptionArabic} | {oldDetail.ServiceDetailDescriptionEnglish}";

            results.Add(new ServiceComparison
            {
                WorkflowInstanceID = workflowInstanceId,
                ServiceCatalogueItemID = newServiceId,
                PropertyName = $"ServiceDetail_{oldDetail.DetailTypeCode}",
                Action = "Deleted",
                OldValue = oldValueCombined,
                NewValue = null,
                ComparisonDate = DateTime.Now,
                CreatedByUserAccountID = userId,
                CreationDate = DateTime.Now,
                ModifiedByUserAccountID = userId,
                ModificationDate = DateTime.Now
            });
        }
    }

    #endregion

}
