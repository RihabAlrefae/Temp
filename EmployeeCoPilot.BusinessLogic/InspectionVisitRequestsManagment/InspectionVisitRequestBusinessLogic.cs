using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.InspectionVisitManagement;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement.Engine;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.InspectionVisitManagment;
using EmployeeCoPilot.DataAccess.DTO;
using EmployeeCoPilot.DataAccess.DTOs;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.BusinessLogic.ServiceCatalogueRequestsManagement;

public class InspectionVisitRequestBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    private CacheService _cacheService;
    public InspectionVisitRequestBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public InspectionVisitRequestBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults, CacheService cacheService) : base(context, businessValidationResults)
    {
        _cacheService = cacheService;
    }

    public InspectionVisitRequestBusinessLogic() : base()
    {

    }

    public InspectionVisitRequestBusinessLogic(CacheService cacheService) : base()
    {
        _cacheService = cacheService;
    }


    public List<BaseEntity> GetScheduledInspectionVisitRequestsList(InspectionVisitRequestsAdvanceSearchCriteria searchCriteria,
        out int TotalRecordsCount)
    {
        var inspectionConfiguration = new InspectionVisitBusinessLogic(Context, BusinessValidationResults, _cacheService);
        var userType = inspectionConfiguration.GetUserType(searchCriteria.CurrentLoggedInUserID);
        if (userType == InspectionUserType.MANAGER)
        {
            if (searchCriteria.InspectorUserAccountID == null)
            {
                searchCriteria.RequestScope = WorkflowInstanceRequestScope.ALL_REQUESTS;
            }
            else
            {
                searchCriteria.RequestScope = WorkflowInstanceRequestScope.USER_REQUESTS;
                searchCriteria.OwnerUserAccountID = searchCriteria.InspectorUserAccountID;
            }
        }
        else
        {
            searchCriteria.RequestScope = WorkflowInstanceRequestScope.USER_REQUESTS;
            searchCriteria.OwnerUserAccountID = searchCriteria.CurrentLoggedInUserID;
        }

        searchCriteria.RequestStatus = WorkflowInstanceRequestStatus.IN_PROGRESS;
        searchCriteria.StepCodes = [InspectionVisitStepCodes.VISIT_SCHEDULED];
        InspectionVisitDataAccess entityDataAccess = new InspectionVisitDataAccess(Context);

        return entityDataAccess.GetRequests(searchCriteria, out TotalRecordsCount);
    }

    public List<BaseEntity> GetOnGoingInspectionVisitRequestsList(InspectionVisitRequestsAdvanceSearchCriteria searchCriteria,
        out int TotalRecordsCount)
    {
        var inspectionConfiguration = new InspectionVisitBusinessLogic(Context, BusinessValidationResults, _cacheService);
        var userType = inspectionConfiguration.GetUserType(searchCriteria.CurrentLoggedInUserID);
        if (userType == InspectionUserType.MANAGER)
        {
            if (searchCriteria.InspectorUserAccountID == null)
            {
                searchCriteria.RequestScope = WorkflowInstanceRequestScope.ALL_REQUESTS;
            }
            else
            {
                searchCriteria.RequestScope = WorkflowInstanceRequestScope.USER_REQUESTS;
                searchCriteria.OwnerUserAccountID = searchCriteria.InspectorUserAccountID;
            }
        }
        else
        {
            searchCriteria.RequestScope = WorkflowInstanceRequestScope.USER_REQUESTS;
            searchCriteria.OwnerUserAccountID = searchCriteria.CurrentLoggedInUserID;
        }

        searchCriteria.RequestStatus = WorkflowInstanceRequestStatus.IN_PROGRESS;
        searchCriteria.StepCodes = [InspectionVisitStepCodes.SITE_VISIT];

        InspectionVisitDataAccess entityDataAccess = new InspectionVisitDataAccess(Context);

        return entityDataAccess.GetRequests(searchCriteria, out TotalRecordsCount);
    }

    public List<BaseEntity> GetCompletedInspectionVisitRequestsList(InspectionVisitRequestsAdvanceSearchCriteria searchCriteria,
        out int TotalRecordsCount)
    {

        var inspectionConfiguration = new InspectionVisitBusinessLogic(Context, BusinessValidationResults, _cacheService);
        var userType = inspectionConfiguration.GetUserType(searchCriteria.CurrentLoggedInUserID);
        if (userType == InspectionUserType.INSPECTOR)
        {
            var userSiteTypeResponsible = inspectionConfiguration.GetInspectionSiteTypeUserResponsibleFor(searchCriteria.CurrentLoggedInUserID);
            searchCriteria.InspectionSiteTypeID = userSiteTypeResponsible.ToList();
        }

        searchCriteria.RequestScope = WorkflowInstanceRequestScope.ALL_REQUESTS;
        searchCriteria.RequestStatus = WorkflowInstanceRequestStatus.COMPLETED;
        searchCriteria.StepCodes = [InspectionVisitStepCodes.SITE_VISIT];

        InspectionVisitDataAccess entityDataAccess = new InspectionVisitDataAccess(Context);

        return entityDataAccess.GetRequests(searchCriteria, out TotalRecordsCount);
    }

    public List<BaseEntity> GetCompletedInspectionHistoryForSite(InspectionVisitRequestsAdvanceSearchCriteria searchCriteria,
        out int TotalRecordsCount)
    {
        TotalRecordsCount = 0;

        searchCriteria.BusinessTypeCode = BusinesTypeCodes.INSPECTION;
        searchCriteria.RequestScope = WorkflowInstanceRequestScope.ALL_REQUESTS;
        searchCriteria.RequestStatus = WorkflowInstanceRequestStatus.COMPLETED;
        searchCriteria.StepCodes = [InspectionVisitStepCodes.SITE_VISIT];

        InspectionVisitDataAccess entityDataAccess = new InspectionVisitDataAccess(Context);

        return entityDataAccess.GetRequests(searchCriteria, out TotalRecordsCount);
    }




    public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer,
        int operatingUserAccountId)
    {
        if (formInitContainer.FormCode == ObjectsContants.INSPECTION_VISIT_REQUESTS_LIST)
        {
            BaseEntityList inspectionVisitsRequests = new BaseEntityList();
            inspectionVisitsRequests.List = new List<BaseEntity>();
            return inspectionVisitsRequests;
        }
        else if (formInitContainer.FormCode == ObjectsContants.INSPECTION_VISIT_REQUEST_DETAILS)
        {
            return null;
        }
        else
            return null;
    }

    public BaseEntity CreateBusinessEntity()
    {
        throw new NotImplementedException();
    }

    public override List<BusinessValidationResult> ValidateBeforeSave(BaseEntity entity, int operatingUserAccountId)
    {
        var businessValidationResults = new List<BusinessValidationResult>();
        WorkflowInstanceStepBusinessLogic workflowInstanceStepBusinessLogic = new WorkflowInstanceStepBusinessLogic(Context, BusinessValidationResults);
        businessValidationResults = workflowInstanceStepBusinessLogic.ValidateBeforeSave(entity, operatingUserAccountId);

        var workflowInstanceStep = entity as WorkflowInstanceStep;
        if (workflowInstanceStep != null &&
            workflowInstanceStep.StepCode == InspectionVisitStepCodes.SITE_VISIT &&
            workflowInstanceStep.OperationType == WorkFlowStepActions.NEW_STEP
            )
        {
            if (string.IsNullOrEmpty(workflowInstanceStep.StepComment))
            {
                businessValidationResults.Add(new BusinessValidationResult()
                {
                    ValidationType = ValidationResultType.Error,
                    ValidationCode = "ERROR_INSPECTION_VISTI_FINALIZE_REQUEST_NOTE_REQUIRED",
                    LocalizedNeeded = true,
                    ValidationText = "حقل ملاحظات الزيارة إلزامي، الرجاء إدخال المعلومات المطلوبة.",
                });
            }

            IWorkflowEngine workflowEngine = new WorkflowEngine(Context, BusinessValidationResults, _cacheService);
            var workflowInstance = workflowEngine.GetInstanceById(workflowInstanceStep.WorkflowInstanceID, operatingUserAccountId) as WorkflowInstance;

            var inspectionVisitCriteriaBusinessLogic = new InspectionVisitCriteriaBusinessLogic(Context, BusinessValidationResults);
            var visitCriterias = inspectionVisitCriteriaBusinessLogic.GetInspectionVisitCriterias(workflowInstance!.BusinessEntityID);

            var NotAssessed = visitCriterias.Where(c => c.Value == null);
            if (NotAssessed.Count() > 0)
            {
                var inspectionCriteriaConfigurationBusinessLogic = new InspectionCriteriaConfigurationBusinessLogic(Context, BusinessValidationResults);
                var visitCriteriasConfigurations = inspectionCriteriaConfigurationBusinessLogic.GetInspectionCriteriaConfigurationsByIds(NotAssessed.Select(c => c.InspectionCriteriaConfigurationID).ToArray()).OrderBy(c => c.InspectionCategoryID);

                var lookupManager = new LookupManager(_cacheService);
                var inspectionCategoryItems = lookupManager.GetAllByLookupCode(CachedConstants.INSPECTION_CRITERIA_CATEGORY);

                var formattedItems = "<ol>";
                foreach (var categoryId in visitCriteriasConfigurations.Select(c => c.InspectionCategoryID).Distinct().ToArray())
                {
                    formattedItems += "<li>";
                    formattedItems += inspectionCategoryItems.First(l => l.Value == categoryId.ToString()).Text;
                    var categoryCriterias = visitCriteriasConfigurations.Where(c => c.InspectionCategoryID == categoryId).Select(item => $"<li>{item.NameAr}</li>");
                    string NotAssessedString = string.Join(Environment.NewLine, categoryCriterias);
                    formattedItems += "<ul>" + NotAssessedString + "</ul>";
                    formattedItems += "</li>";

                }
                formattedItems += "</ol>";



                businessValidationResults.Add(new BusinessValidationResult()
                {
                    ValidationType = ValidationResultType.Error,
                    ValidationCode = "ERROR_INSPECTION_VISTI_FINALIZE_REQUEST_NOT_ALL_CRITERIAS_ASSESSED",
                    LocalizedNeeded = true,
                    ValidationText = string.Format($"لا يمكن إنهاء الزيارة قبل تقييم جميع المحددات, المحددات التي لم يتم تقييمها {0}"),
                    ArabicDelimetersValues = new List<string> { formattedItems },
                    EnglishDelimetersValues = new List<string> { formattedItems },
                });
            }
        }


        return businessValidationResults;
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        IWorkflowEngine workflowEngine = new WorkflowEngine(Context, BusinessValidationResults, _cacheService);
        var workflowInstanceStep = entity as WorkflowInstanceStep;

        switch (workflowInstanceStep.OperationType)
        {
            case WorkFlowStepActions.NEW_STEP:
                MoveForwardWorkflowContainer sendRequestWorkflowContainer = new MoveForwardWorkflowContainer
                {
                    InstanceId = workflowInstanceStep.WorkflowInstanceID,
                    CurrentStepId = workflowInstanceStep.WorkflowInstanceStepID,
                    ActionCode = WorkflowStepActionCodes.Submit,
                    OwnerUserAccountID = operatingUserAccountId,
                    Comment = workflowInstanceStep.StepComment,
                    InheritOwnerFromWorkflowOnLastStep = false,
                };
                var savedWorkflowInstance = workflowEngine.MoveForward(sendRequestWorkflowContainer, operatingUserAccountId);

                if (savedWorkflowInstance.CompletedDate is not null)
                {
                    var inspectionVisitBusinessLogic = new InspectionVisitBusinessLogic(Context, BusinessValidationResults, _cacheService);
                    var inspectionVisit = inspectionVisitBusinessLogic.GetForEdit(savedWorkflowInstance.BusinessEntityID, operatingUserAccountId) as InspectionVisit;
                    inspectionVisitBusinessLogic.CompleteVisit(inspectionVisit!, operatingUserAccountId);

                }

                break;
            case WorkFlowStepActions.NEW_STEP_WITH_START:
                MoveForwardWorkflowContainer newStepWorkflowContainer = new MoveForwardWorkflowContainer
                {
                    InstanceId = workflowInstanceStep.WorkflowInstanceID,
                    CurrentStepId = workflowInstanceStep.WorkflowInstanceStepID,
                    ActionCode = WorkflowStepActionCodes.Submit,
                    OwnerUserAccountID = operatingUserAccountId,
                    Comment = workflowInstanceStep.StepComment,
                    InheritOwnerFromWorkflowOnLastStep = false,
                };
                var workflowInstance = workflowEngine.MoveForward(newStepWorkflowContainer, operatingUserAccountId);

                var activeStep = workflowEngine.GetActiveStep(workflowInstance.WorkflowInstanceID);

                workflowEngine.StartWorkingOnStep(activeStep.WorkflowInstanceStepID, operatingUserAccountId);

                // Do Business
                // 1. Get Inspection Visit
                var inspectionVisitBusinessLogic_ForStart = new InspectionVisitBusinessLogic(Context, BusinessValidationResults, _cacheService);
                var inspectionVisit_ForStart = inspectionVisitBusinessLogic_ForStart.Get(workflowInstance.BusinessEntityID, operatingUserAccountId) as VW_INSPECTION_VISIT;

                // 2. From Lookup Get All Criteria Categories under Visit Inspection Type.
                var lookupManager = new LookupManager(_cacheService);
                var allInspectionCriteriaCategories = lookupManager.GetAllByLookupCode(CachedConstants.INSPECTION_CRITERIA_CATEGORY);
                var visitInspectionTypeCriteriaCategories = lookupManager.FilterCachedLookup(allInspectionCriteriaCategories, null, null, inspectionVisit_ForStart.InspectionTypeID.ToString());

                // 3. From InspectionCriteriaConfigurations Get All Criterias Which Under visitInspectionTypeCriteriaCategories
                var inspectionCriteriaConfigurationBusinessLogic = new InspectionCriteriaConfigurationBusinessLogic(Context, BusinessValidationResults);
                var inspectionCriteriaConfigurations = inspectionCriteriaConfigurationBusinessLogic.GetInspectionCriteriaConfigurationsByInspectionCategoryIDs(visitInspectionTypeCriteriaCategories.Select(i => i.GetIdentity()).ToArray());

                // 4. Insert the Configurations in Inspection Visit
                var inspectionVisitCriteriaBusinessLogic = new InspectionVisitCriteriaBusinessLogic(Context, BusinessValidationResults);

                #region Previous completed visit

                //get Previous completed visit to copy the last config value
                var lastVisitConfigValues = new Dictionary<int, int?>();

                if (inspectionVisit_ForStart?.InspectionSiteID is not null)
                {
                    var lastVisit = inspectionVisitBusinessLogic_ForStart
                        .GetPreviousCompletedVisit((int)inspectionVisit_ForStart.InspectionSiteID, inspectionVisit_ForStart.InspectionTypeID)
                        as VW_INSPECTION_VISIT;

                    if (lastVisit != null)
                    {

                        var inspectionVisit = inspectionVisitBusinessLogic_ForStart.GetForEdit(workflowInstance.BusinessEntityID, operatingUserAccountId) as InspectionVisit;
                        inspectionVisit.FollowedUpVisitID = lastVisit.GetIdentity();
                        inspectionVisitBusinessLogic_ForStart.ValidateAndPerformSave(inspectionVisit, operatingUserAccountId);

                        foreach (var config in inspectionCriteriaConfigurations)
                        {
                            var lastCriteria = inspectionVisitCriteriaBusinessLogic
                                .Get(lastVisit.InspectionVisitID, config.GetIdentity());

                            if (lastCriteria != null)
                            {
                                lastVisitConfigValues[config.GetIdentity()] = lastCriteria.Value;
                            }
                        }
                    }
                }

                #endregion

                foreach (var inspectionCriteriaConfiguration in inspectionCriteriaConfigurations)
                {

                    var inspectionVisitCriteria = inspectionVisitCriteriaBusinessLogic.InitNewVisitCriteria(inspectionVisit_ForStart.GetIdentity(), inspectionCriteriaConfiguration.GetIdentity());
                    // If we found a previous value, copy it
                    if (lastVisitConfigValues.TryGetValue(inspectionCriteriaConfiguration.GetIdentity(), out var prevValue))
                    {
                        if (inspectionVisit_ForStart.IsFollowup == true)
                        {
                            ((InspectionVisitCriteria)inspectionVisitCriteria).Value = prevValue;

                        }
                              ((InspectionVisitCriteria)inspectionVisitCriteria).LastVisitValue = prevValue;
                    }
                    inspectionVisitCriteriaBusinessLogic.ValidateAndPerformSave(inspectionVisitCriteria, operatingUserAccountId);
                }



                break;
            case WorkFlowStepActions.CANCEL_STEP:
                // 1. Cancel Workflow
                var canceledWorkflowInstance = workflowEngine.CancelWorkflow(workflowInstanceStep.WorkflowInstanceID, operatingUserAccountId);

                // 2. Cancel Inspection Visit
                var inspectionVisitBusinessLogic_ForCancel = new InspectionVisitBusinessLogic(Context, BusinessValidationResults, _cacheService);
                var canceledInspectionVisit = inspectionVisitBusinessLogic_ForCancel.GetForEdit(canceledWorkflowInstance.BusinessEntityID, operatingUserAccountId) as InspectionVisit;
                inspectionVisitBusinessLogic_ForCancel.CancelVisit(canceledInspectionVisit!, operatingUserAccountId);

                // 3. Delete al Visit Criterias
                var inspectionVisitCriteriaBusinessLogic_ForDelete = new InspectionVisitCriteriaBusinessLogic(Context, BusinessValidationResults);
                var visitCriterias = inspectionVisitCriteriaBusinessLogic_ForDelete.GetInspectionVisitCriterias(canceledInspectionVisit!.InspectionVisitID);
                foreach (var visitCriteria in visitCriterias)
                {
                    inspectionVisitCriteriaBusinessLogic_ForDelete.ValidateAndPerformDelete(visitCriteria, operatingUserAccountId);
                }
                break;
        }
        return entity;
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

}
