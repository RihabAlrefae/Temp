using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement.Engine;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.AppointmentManagement;
using EmployeeCoPilot.DataAccess.DTO;
using EmployeeCoPilot.DataAccess.DTOs;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Appointments;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;


namespace EmployeeCoPilot.BusinessLogic.AppointmentManagement;

public class AppointmentRequestBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    private CacheService _cacheService;

    public AppointmentRequestBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }
    public AppointmentRequestBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults, CacheService cacheService) : base(context, businessValidationResults)
    {
        _cacheService = cacheService;
    }

    public AppointmentRequestBusinessLogic() : base()
    {

    }

    public AppointmentRequestBusinessLogic(CacheService cacheService) : base()
    {
        _cacheService = cacheService;
    }

    public List<BaseEntity> GetPendingReviewAppointments(AppointmentsAdvanceSearchCriteria searchCriteria,
    out int TotalRecordsCount)
    {
        int? userResponsibleForServiceId = null;
        var appointmentBusinessLogic = new AppointmentBusinessLogic(Context, BusinessValidationResults, _cacheService);
        string? userType =  appointmentBusinessLogic.GetUserType(searchCriteria.CurrentLoggedInUserID, out userResponsibleForServiceId);

        if (userType == null)
        {
            TotalRecordsCount = 0;
            return new List<BaseEntity>();
        }

        searchCriteria.RequestedServiceID = userResponsibleForServiceId;
        searchCriteria.RequestScope = WorkflowInstanceRequestScope.USER_REQUESTS;
        searchCriteria.RequestStatus = WorkflowInstanceRequestStatus.IN_PROGRESS;
        searchCriteria.OwnerUserAccountID = searchCriteria.CurrentLoggedInUserID;

        if (userType == AppointmentUserType.MAIN_SERVICE_REQUEST_RECEIVER)
        {
            searchCriteria.StepCodes = [AppointmentServiceStepCodes.APPOINTMENT_REQUEST_REVIEW];
        }
        else if(userType == AppointmentUserType.SERVICE_REQUEST_DELEGATER)
        {
            searchCriteria.StepCodes = [AppointmentServiceStepCodes.APPOINTMENT_REQUEST_DELEGATION];
        }

        AppointmentDataAccess entityDataAccess = new AppointmentDataAccess(Context);
        return entityDataAccess.GetRequests(searchCriteria, out TotalRecordsCount);
    }

    public List<BaseEntity> GetDelegatedAppointments(AppointmentsAdvanceSearchCriteria searchCriteria,
    out int TotalRecordsCount)
    {
        int? userResponsibleForServiceId = null;
        var appointmentBusinessLogic = new AppointmentBusinessLogic(Context, BusinessValidationResults, _cacheService);
        string? userType =  appointmentBusinessLogic.GetUserType(searchCriteria.CurrentLoggedInUserID, out userResponsibleForServiceId);

        if (userType == null)
        {
            TotalRecordsCount = 0;
            return new List<BaseEntity>();
        }
        if (userType == AppointmentUserType.SERVICE_REQUEST_DELEGATER)
        {
            TotalRecordsCount = 0;
            return new List<BaseEntity>();
        }

        if (userType == AppointmentUserType.MAIN_SERVICE_REQUEST_RECEIVER)
        {
            searchCriteria.RequestedServiceID = userResponsibleForServiceId;
            searchCriteria.RequestScope = WorkflowInstanceRequestScope.ALL_REQUESTS;
            searchCriteria.RequestStatus = WorkflowInstanceRequestStatus.IN_PROGRESS;
            searchCriteria.StepCodes = [AppointmentServiceStepCodes.APPOINTMENT_REQUEST_DELEGATION];
        }

        AppointmentDataAccess entityDataAccess = new AppointmentDataAccess(Context);
        return entityDataAccess.GetRequests(searchCriteria, out TotalRecordsCount);
    }

    public List<BaseEntity> GetPendingVisitAppointments(AppointmentsAdvanceSearchCriteria searchCriteria,
   out int TotalRecordsCount)
    {
        int? userResponsibleForServiceId = null;
        var appointmentBusinessLogic = new AppointmentBusinessLogic(Context, BusinessValidationResults, _cacheService);
        string? userType = appointmentBusinessLogic.GetUserType(searchCriteria.CurrentLoggedInUserID, out userResponsibleForServiceId);

        if (userType == null)
        {
            TotalRecordsCount = 0;
            return new List<BaseEntity>();
        }

        searchCriteria.RequestedServiceID = userResponsibleForServiceId;
        searchCriteria.RequestScope = WorkflowInstanceRequestScope.USER_REQUESTS;
        searchCriteria.RequestStatus = WorkflowInstanceRequestStatus.PENDING;
        searchCriteria.StepCodes = [AppointmentServiceStepCodes.APPOINTMENT_VISIT_COMPLETION];
        searchCriteria.OwnerUserAccountID = searchCriteria.CurrentLoggedInUserID;

        AppointmentDataAccess entityDataAccess = new AppointmentDataAccess(Context);
        return entityDataAccess.GetRequests(searchCriteria, out TotalRecordsCount);
    }

    public List<BaseEntity> GetOnGoingAppointmentVisits(AppointmentsAdvanceSearchCriteria searchCriteria,
    out int TotalRecordsCount)
    {
        int? userResponsibleForServiceId = null;
        var appointmentBusinessLogic = new AppointmentBusinessLogic(Context, BusinessValidationResults, _cacheService);
        string? userType = appointmentBusinessLogic.GetUserType(searchCriteria.CurrentLoggedInUserID, out userResponsibleForServiceId);

        if (userType == null)
        {
            TotalRecordsCount = 0;
            return new List<BaseEntity>();
        }

        searchCriteria.RequestedServiceID = userResponsibleForServiceId;
        searchCriteria.RequestScope = WorkflowInstanceRequestScope.USER_REQUESTS;
        searchCriteria.RequestStatus = WorkflowInstanceRequestStatus.IN_PROGRESS;
        searchCriteria.StepCodes = [AppointmentServiceStepCodes.APPOINTMENT_VISIT_COMPLETION];
        searchCriteria.OwnerUserAccountID = searchCriteria.CurrentLoggedInUserID;

        AppointmentDataAccess entityDataAccess = new AppointmentDataAccess(Context);
        return entityDataAccess.GetRequests(searchCriteria, out TotalRecordsCount);
    }

    public List<BaseEntity> GetCompletedAppointmentVisits(AppointmentsAdvanceSearchCriteria searchCriteria,
    out int TotalRecordsCount)
    {
        int? userResponsibleForServiceId = null;
        var appointmentBusinessLogic = new AppointmentBusinessLogic(Context, BusinessValidationResults, _cacheService);
        string? userType = appointmentBusinessLogic.GetUserType(searchCriteria.CurrentLoggedInUserID, out userResponsibleForServiceId);

        if (userType == null)
        {
            TotalRecordsCount = 0;
            return new List<BaseEntity>();
        }

        searchCriteria.RequestedServiceID = userResponsibleForServiceId;
        searchCriteria.RequestStatus = WorkflowInstanceRequestStatus.COMPLETED;
        searchCriteria.StepCodes = [AppointmentServiceStepCodes.APPOINTMENT_VISIT_COMPLETION];

        if (userType == AppointmentUserType.MAIN_SERVICE_REQUEST_RECEIVER)
        {
            searchCriteria.RequestScope = WorkflowInstanceRequestScope.ALL_REQUESTS;
        }
        else if (userType == AppointmentUserType.SERVICE_REQUEST_DELEGATER)
        {
            searchCriteria.RequestScope = WorkflowInstanceRequestScope.USER_REQUESTS;
            searchCriteria.OwnerUserAccountID = searchCriteria.CurrentLoggedInUserID;
        }

        AppointmentDataAccess entityDataAccess = new AppointmentDataAccess(Context);
        return entityDataAccess.GetRequests(searchCriteria, out TotalRecordsCount);
    }

    public List<BaseEntity> GetCancelledAppointmentVisits(AppointmentsAdvanceSearchCriteria searchCriteria,
    out int TotalRecordsCount)
    {
        int? userResponsibleForServiceId = null;
        var appointmentBusinessLogic = new AppointmentBusinessLogic(Context, BusinessValidationResults, _cacheService);
        string? userType = appointmentBusinessLogic.GetUserType(searchCriteria.CurrentLoggedInUserID, out userResponsibleForServiceId);

        if (userType == null)
        {
            TotalRecordsCount = 0;
            return new List<BaseEntity>();
        }

        searchCriteria.RequestedServiceID = userResponsibleForServiceId;
        searchCriteria.RequestStatus = WorkflowInstanceRequestStatus.TERMINATED;

        if (userType == AppointmentUserType.MAIN_SERVICE_REQUEST_RECEIVER)
        {
            searchCriteria.RequestScope = WorkflowInstanceRequestScope.ALL_REQUESTS;
        }
        else if (userType == AppointmentUserType.SERVICE_REQUEST_DELEGATER)
        {
            searchCriteria.StepCodes = [
                                         AppointmentServiceStepCodes.APPOINTMENT_REQUEST_DELEGATION,
                                         AppointmentServiceStepCodes.APPOINTMENT_VISIT_COMPLETION,
                                       ];

            searchCriteria.RequestScope = WorkflowInstanceRequestScope.USER_REQUESTS;
            searchCriteria.OwnerUserAccountID = searchCriteria.CurrentLoggedInUserID;
        }

        AppointmentDataAccess entityDataAccess = new AppointmentDataAccess(Context);
        return entityDataAccess.GetRequests(searchCriteria, out TotalRecordsCount);
    }


    public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
    {
        if (formInitContainer.FormCode == ObjectsContants.APPOINTMENT_REQUESTS_LIST)
        {
            BaseEntityList inspectionVisitsRequests = new BaseEntityList();
            inspectionVisitsRequests.List = new List<BaseEntity>();
            return inspectionVisitsRequests;
        }
        else if (formInitContainer.FormCode == ObjectsContants.APPOINTMENT_EDIT)
        {
            return null;
        }
        else
            return null;

    }

    public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        Appointment appointment = new Appointment();


        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIBusinessLogicBaseClass uiBusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, Context, BusinessValidationResults);

        uiBusinessLogicBaseClass.ConvertToModel(appointment, formContent, formCode, objectId, operatingUserAccountId);

        return appointment;
    }


    public BaseEntity CreateBusinessEntity()
    {
        throw new NotImplementedException();
    }


    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        IWorkflowEngine workflowEngine = new WorkflowEngine(Context, BusinessValidationResults, _cacheService);
        var workflowInstanceStep = entity as WorkflowInstanceStep;
        switch (workflowInstanceStep.OperationType)
        {
            case WorkFlowStepActions.START_STEP:
                workflowEngine.StartWorkingOnStep(workflowInstanceStep.WorkflowInstanceStepID, operatingUserAccountId);
                break;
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
                    var appointmentBusinessLogic = new AppointmentBusinessLogic(Context, BusinessValidationResults, _cacheService);
                    var appointment = appointmentBusinessLogic.GetForEdit(savedWorkflowInstance.BusinessEntityID, operatingUserAccountId) as Appointment;
                    appointmentBusinessLogic.CompleteAppointment(appointment!, operatingUserAccountId);
                }
                break ;

            case WorkFlowStepActions.NEW_STEP_WITH_PICK:

                MoveForwardWorkflowContainer delegateRequestWorkflowContainer = new MoveForwardWorkflowContainer
                {
                    InstanceId = workflowInstanceStep.WorkflowInstanceID,
                    CurrentStepId = workflowInstanceStep.WorkflowInstanceStepID,
                    ActionCode = WorkflowStepActionCodes.Delegate,
                    OwnerUserAccountID = operatingUserAccountId,
                    Comment = workflowInstanceStep.StepComment,
                    InheritOwnerFromWorkflowOnLastStep = false,
                };

                var delegatedWorkflowInstance = workflowEngine.MoveForward(delegateRequestWorkflowContainer, operatingUserAccountId);

                var activeStep = workflowEngine.GetActiveStep(delegatedWorkflowInstance.WorkflowInstanceID);

                int delgatedUser = workflowInstanceStep.OwnerUserAccountID ?? 0;
                workflowEngine.PickStep(activeStep.WorkflowInstanceStepID, delgatedUser);

                break;
            case WorkFlowStepActions.CANCEL_STEP:
                // 1. Cancel Workflow
                var canceledWorkflowInstance = workflowEngine.CancelWorkflow(workflowInstanceStep.WorkflowInstanceID, operatingUserAccountId);

                // 2. Cancel Appointment
                var appointmentBusinessLogic_ForCancel = new AppointmentBusinessLogic(Context, BusinessValidationResults, _cacheService);
                var canceledAppointment = appointmentBusinessLogic_ForCancel.GetForEdit(canceledWorkflowInstance.BusinessEntityID, operatingUserAccountId) as Appointment;
                appointmentBusinessLogic_ForCancel.CancelAppointment(canceledAppointment!, workflowInstanceStep.StepComment, operatingUserAccountId);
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
