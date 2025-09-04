using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement;
using EmployeeCoPilot.DataAccess.DTO;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.BusinessLogic.WorkFlowManagement.Engine;

public class WorkflowEngine : IWorkflowEngine
{
    private AppDbContext _context { get; set; }
    private List<BusinessValidationResult> _businessValidationResults { get; set; }
    private CacheService _cacheService { get; set; }

    public WorkflowEngine()
    {

    }
    public WorkflowEngine(AppDbContext context,
       List<BusinessValidationResult> businessValidationResults)
    {
        _context = context;
        _businessValidationResults = businessValidationResults;
    }

    public WorkflowEngine(AppDbContext context,
       List<BusinessValidationResult> businessValidationResults,
       CacheService cacheService)
    {
        _context = context;
        _businessValidationResults = businessValidationResults;
        _cacheService = cacheService;
    }



    public BaseEntity? GetInstanceById(int instanceId, int currentUserId)
    {
        WorkflowInstanceBusinessLogic workflowInstanceBusinessLogic = new WorkflowInstanceBusinessLogic(_context, _businessValidationResults);
        var workflowInstanceStatusBusinessLogic = new WorkflowInstanceStatusBusinessLogic(_context, _businessValidationResults, _cacheService);

        var workflowInstance = workflowInstanceBusinessLogic.Get(instanceId, currentUserId) as WorkflowInstance;
        workflowInstance.StatusCode = workflowInstanceStatusBusinessLogic.GetInstanceStatusById(workflowInstance.WorkflowStatusID);
        return workflowInstance;
    }

    public BaseEntity? GetInstanceByStep(BaseEntity step, int operatingUserAccountId)
    {
        var stepObj = step as WorkflowInstanceStep;
        WorkflowInstanceBusinessLogic workflowInstanceBusinessLogic = new WorkflowInstanceBusinessLogic(_context, _businessValidationResults);
        return workflowInstanceBusinessLogic.Get(stepObj!.WorkflowInstanceID, operatingUserAccountId);
    }


    public WorkflowInstanceStep? GetActiveStep(int instanceId)
    {
        var workflowInstanceStepBusinessLogic = new WorkflowInstanceStepBusinessLogic(_context, _businessValidationResults);
        var workflowInstanceStepStatusBusinessLogic = new WorkflowInstanceStepStatusBusinessLogic(_context, _businessValidationResults, _cacheService);
        var workflowDefinitionStepBusinessLogic = new WorkflowDefinitionStepBusinessLogic(_context, _businessValidationResults);

        var instance = GetInstanceById(instanceId, -1) as WorkflowInstance;

        var workflowInstanceStep = workflowInstanceStepBusinessLogic.GetActiveStep(instanceId, -1);
        if (workflowInstanceStep is null)
            return null;

        workflowInstanceStep.WorkflowStatusCode = instance!.StatusCode;
        workflowInstanceStep.StepStatusCode = workflowInstanceStepStatusBusinessLogic.GetStepStatusById(workflowInstanceStep.WorkflowStepStatusID);

        var currentStepDefinition = workflowDefinitionStepBusinessLogic.Get(workflowInstanceStep.WorkflowDefinitionStepID, -1) as WorkflowDefinitionStep;
        workflowInstanceStep.StepCode = currentStepDefinition.Code;
        workflowInstanceStep.StepNameArabic = currentStepDefinition.Name;
        workflowInstanceStep.StepNameEnglish = currentStepDefinition.Name;

        return workflowInstanceStep;
    }

    public WorkflowInstanceStep? GetLastStep(int instanceId, int operatingUserAccountId)
    {
        var workflowInstanceStepBusinessLogic = new WorkflowInstanceStepBusinessLogic(_context, _businessValidationResults);
        var workflowInstanceStepStatusBusinessLogic = new WorkflowInstanceStepStatusBusinessLogic(_context, _businessValidationResults, _cacheService);
        var workflowDefinitionStepBusinessLogic = new WorkflowDefinitionStepBusinessLogic(_context, _businessValidationResults);

        var instance = GetInstanceById(instanceId, -1) as WorkflowInstance;

        var workflowInstanceStep = workflowInstanceStepBusinessLogic.GetInstanceLastStep(instanceId, operatingUserAccountId) as WorkflowInstanceStep;
        var currentStepDefinition = workflowDefinitionStepBusinessLogic.Get(workflowInstanceStep.WorkflowDefinitionStepID, -1) as WorkflowDefinitionStep;
        workflowInstanceStep.StepCode = currentStepDefinition.Code;
        workflowInstanceStep.StepStatusCode = workflowInstanceStepStatusBusinessLogic.GetStepStatusById(workflowInstanceStep.WorkflowStepStatusID);
        workflowInstanceStep.WorkflowStatusCode = instance!.StatusCode;
        return workflowInstanceStep;
    }


    public WorkflowInstanceStep? GetStep(int stepId, int operatingUserAccountId)
    {
        var workflowInstanceStepBusinessLogic = new WorkflowInstanceStepBusinessLogic(_context, _businessValidationResults);
        var workflowInstanceStepStatusBusinessLogic = new WorkflowInstanceStepStatusBusinessLogic(_context, _businessValidationResults, _cacheService);

        var workflowInstanceStep = workflowInstanceStepBusinessLogic.Get(stepId, operatingUserAccountId) as WorkflowInstanceStep;

        var instance = GetInstanceById(workflowInstanceStep.WorkflowInstanceID, -1) as WorkflowInstance;

        workflowInstanceStep.WorkflowStatusCode = instance!.StatusCode;
        workflowInstanceStep.StepStatusCode = workflowInstanceStepStatusBusinessLogic.GetStepStatusById(workflowInstanceStep.WorkflowStepStatusID);

        return workflowInstanceStep;
    }

    public WorkflowInstanceStep? GetLastCompletedStepByInstanceId(int instanceId, int operatingUserAccountId)
    {
        var workflowInstanceStepBusinessLogic = new WorkflowInstanceStepBusinessLogic(_context, _businessValidationResults);
        var workflowInstanceStep = workflowInstanceStepBusinessLogic.GetLastCompletedStepByInstanceId(instanceId, operatingUserAccountId) as WorkflowInstanceStep;
        return workflowInstanceStep;

    }

    public BaseEntity PickStep(int id, int operatingUserAccountId)
    {
        var workflowInstanceStepBusinessLogic = new WorkflowInstanceStepBusinessLogic(_context, _businessValidationResults);
        var step = workflowInstanceStepBusinessLogic.Get(id, operatingUserAccountId);
        step = workflowInstanceStepBusinessLogic.PickStep(step, operatingUserAccountId);
        workflowInstanceStepBusinessLogic.ValidateAndPerformSave(step, operatingUserAccountId);
        return step;
    }

    public BaseEntity StartWorkingOnStep(int id, int operatingUserAccountId)
    {
        var workflowInstanceStepBusinessLogic = new WorkflowInstanceStepBusinessLogic(_context, _businessValidationResults);
        var step = workflowInstanceStepBusinessLogic.Get(id, operatingUserAccountId);
        step = workflowInstanceStepBusinessLogic.StartWorkingOnStep(step);
        workflowInstanceStepBusinessLogic.ValidateAndPerformSave(step, operatingUserAccountId);
        return step;
    }

    public int StartWorkflowByCode(StartWorkflowContainer startWorkflowContainer, int operatingUserAccountId)
    {
        BusinessValidationResult businessValidationResults = new BusinessValidationResult();

        var workflowDefinitionBusinessTypeBusinessLogic = new WorkflowDefinitionBusinessTypeBusinessLogic(_context, _businessValidationResults);
        var workflowDefinitionStepBusinessLogic = new WorkflowDefinitionStepBusinessLogic(_context, _businessValidationResults);
        var workflowInstanceBusinessLogic = new WorkflowInstanceBusinessLogic(_context, _businessValidationResults);
        var workflowInstanceStepBusinessLogic = new WorkflowInstanceStepBusinessLogic(_context, _businessValidationResults);
        var workflowInstanceStepStatusBusinessLogic = new WorkflowInstanceStepStatusBusinessLogic(_context, _businessValidationResults, _cacheService);
        var workflowInstanceStatusBusinessLogic = new WorkflowInstanceStatusBusinessLogic(_context, _businessValidationResults, _cacheService);


        var workflowDefinitionBusinessTypeId = workflowDefinitionBusinessTypeBusinessLogic.GetDefinitionBusinessTypeIdByCode(startWorkflowContainer.DefinitionCode);
        var workflowDefinitionId = workflowDefinitionBusinessTypeBusinessLogic.GetDefinitionId(workflowDefinitionBusinessTypeId);
        var workflowDefinitionStartStep = workflowDefinitionStepBusinessLogic.GetStartStep(workflowDefinitionId);

        var workflowInstance = new WorkflowInstance
        {
            WorkflowDefinitionBusinessTypeID = workflowDefinitionBusinessTypeId,
            BusinessEntityID = startWorkflowContainer.BusinessEntityId,
            WorkflowStatusID = workflowInstanceStatusBusinessLogic.GetInstanceStatusByCode(WorkflowStatusCodes.Active),
        };

        workflowInstanceBusinessLogic.ValidateAndPerformSave(workflowInstance, operatingUserAccountId);
        if (workflowInstance == null)
        {
            _businessValidationResults = workflowInstanceBusinessLogic.BusinessValidationResults;
            throw new BusinessValidationException(_businessValidationResults);
        }

        var workflowInstanceStep = new WorkflowInstanceStep
        {
            WorkflowInstanceID = workflowInstance.WorkflowInstanceID,
            WorkflowDefinitionStepID = workflowDefinitionStartStep.WorkflowDefinitionStepID,
            WorkflowStepStatusID = workflowInstanceStepStatusBusinessLogic.GetStepStatusByCode(WorkflowStepStatusCodes.Pending),
            StartDate = DateTime.Now,
            StepComment = startWorkflowContainer.Comment,
            AttachmentFilePath = startWorkflowContainer.AttachmentPath,
            OwnerUserAccountID = startWorkflowContainer.StepOwnerUserAccountID
        };
        workflowInstanceStepBusinessLogic.ValidateAndPerformSave(workflowInstanceStep, operatingUserAccountId);
        return workflowInstance.WorkflowInstanceID;
    }


    public WorkflowInstance? MoveForward(MoveForwardWorkflowContainer moveForwardWorkflowContainer, int operatingUserAccountId)
    {
        var workflowInstanceBusinessLogic = new WorkflowInstanceBusinessLogic(_context, _businessValidationResults);
        var workflowInstanceStepBusinessLogic = new WorkflowInstanceStepBusinessLogic(_context, _businessValidationResults);
        var workflowDefinitionNextStepBusinessLogic = new WorkflowDefinitionNextStepBusinessLogic(_context, _businessValidationResults);
        var workflowDefinitionStepBusinessLogic = new WorkflowDefinitionStepBusinessLogic(_context, _businessValidationResults);
        var workflowInstanceStepStatusBusinessLogic = new WorkflowInstanceStepStatusBusinessLogic(_context, _businessValidationResults, _cacheService);

        var workflowInstance = workflowInstanceBusinessLogic.Get(moveForwardWorkflowContainer.InstanceId, operatingUserAccountId);
        if (workflowInstance == null) return null;

        var currentStep = workflowInstanceStepBusinessLogic.Get(moveForwardWorkflowContainer.CurrentStepId, operatingUserAccountId) as WorkflowInstanceStep;
        if (currentStep == null) return null;


        var currentStepDefinition = workflowDefinitionStepBusinessLogic.Get(currentStep.WorkflowDefinitionStepID, operatingUserAccountId) as WorkflowDefinitionStep;
        if (currentStepDefinition == null) return null;

        currentStep.WorkflowStepStatusID = workflowInstanceStepStatusBusinessLogic.GetStepStatusByCode(WorkflowStepStatusCodes.Completed);
        currentStep.CompletedDate = DateTime.Now;
        currentStep.StepComment = moveForwardWorkflowContainer.Comment;
        currentStep.AttachmentFilePath = moveForwardWorkflowContainer.AttachmentPath;

        workflowInstanceStepBusinessLogic.ValidateAndPerformSave(currentStep, operatingUserAccountId);

        if (currentStepDefinition.IsEnd && moveForwardWorkflowContainer.ActionCode == WorkflowStepActionCodes.Submit)
        {
            return CompleteWorkflow(currentStep.WorkflowInstanceID, operatingUserAccountId);
        }


        var nextStep = workflowDefinitionNextStepBusinessLogic.GetNextStepDefinition(currentStep.WorkflowDefinitionStepID, moveForwardWorkflowContainer.ActionCode!);
        if (nextStep == null) return null;

        var workflowInstanceStep = new WorkflowInstanceStep();
        workflowInstanceStep.WorkflowInstanceID = moveForwardWorkflowContainer.InstanceId;
        workflowInstanceStep.WorkflowDefinitionStepID = nextStep.WorkflowDefintionToStepID;
        workflowInstanceStep.WorkflowStepStatusID = workflowInstanceStepStatusBusinessLogic.GetStepStatusByCode(WorkflowStepStatusCodes.Pending);
        workflowInstanceStep.StepComment = string.Empty;
        workflowInstanceStep.AttachmentFilePath = string.Empty;

        var nextStepDefinition = workflowDefinitionStepBusinessLogic.Get(nextStep.WorkflowDefintionToStepID, operatingUserAccountId) as WorkflowDefinitionStep;
        if (nextStepDefinition == null) return null;

        if (nextStepDefinition.IsEnd)
        {
            if (moveForwardWorkflowContainer.InheritOwnerFromWorkflowOnLastStep)
                workflowInstanceStep.OwnerUserAccountID = workflowInstance.CreatedByUserAccountID;
            else
                workflowInstanceStep.OwnerUserAccountID = moveForwardWorkflowContainer.OwnerUserAccountID;
        }

        if (moveForwardWorkflowContainer.ActionCode == WorkflowStepActionCodes.Return)
        {
            // there is possiblity to know 
            var prevoiousActiveStep = workflowInstanceStepBusinessLogic.GetPreviousActiveStep(workflowInstance.GetIdentity());      // TODO 1- Check the last step that came to my current step as submit,  2- check if its owner is the creater of the work flow, 3-  then send it to him assigned 

            if (prevoiousActiveStep != null && 
                 currentStep.OwnerUserAccountID != workflowInstance.CreatedByUserAccountID &&
                 prevoiousActiveStep.OwnerUserAccountID == workflowInstance.CreatedByUserAccountID && moveForwardWorkflowContainer.InheritOwnerFromWorkflowOnLastStep)

                workflowInstanceStep.OwnerUserAccountID = workflowInstance.CreatedByUserAccountID;
        }
        workflowInstanceStepBusinessLogic.ValidateAndPerformSave(workflowInstanceStep, operatingUserAccountId);

        return workflowInstanceBusinessLogic.Get(moveForwardWorkflowContainer.InstanceId, operatingUserAccountId) as WorkflowInstance;
    }

    public WorkflowInstance? CompleteWorkflow(int instanceId, int operatingUserAccountId)
    {
        var workflowInstanceStepBusinessLogic = new WorkflowInstanceStepBusinessLogic(_context, _businessValidationResults);
        var workflowInstanceBusinessLogic = new WorkflowInstanceBusinessLogic(_context, _businessValidationResults);

        var workflowDefinitionStepBusinessLogic = new WorkflowDefinitionStepBusinessLogic(_context, _businessValidationResults);
        var workflowInstanceStepStatusBusinessLogic = new WorkflowInstanceStepStatusBusinessLogic(_context, _businessValidationResults, _cacheService);
        var workflowInstanceStatusBusinessLogic = new WorkflowInstanceStatusBusinessLogic(_context, _businessValidationResults, _cacheService);


        WorkflowInstanceStep workflowInstanceStep = GetActiveStep(instanceId);

        var workflowDefinitionStep = workflowDefinitionStepBusinessLogic.Get(workflowInstanceStep.WorkflowDefinitionStepID, operatingUserAccountId) as WorkflowDefinitionStep;

        if (!workflowDefinitionStep.IsEnd)
        {
            return null;
        }

        workflowInstanceStep.WorkflowStepStatusID = workflowInstanceStepStatusBusinessLogic.GetStepStatusByCode(WorkflowStepStatusCodes.Completed);
        workflowInstanceStep.CompletedDate = DateTime.Now;

        workflowInstanceStepBusinessLogic.ValidateAndPerformSave(workflowInstanceStep, operatingUserAccountId);

        var instance = workflowInstanceBusinessLogic.Get(instanceId, operatingUserAccountId) as WorkflowInstance;
        instance.WorkflowInstanceID = instanceId;
        instance.CompletedDate = DateTime.Now;
        instance.WorkflowStatusID = workflowInstanceStatusBusinessLogic.GetInstanceStatusByCode(WorkflowStatusCodes.Completed);

        workflowInstanceBusinessLogic.ValidateAndPerformSave(instance, operatingUserAccountId);
        return instance as WorkflowInstance;
    }

    public bool SaveAsDraft(MoveForwardWorkflowContainer moveForwardWorkflowContainer, int operatingUserAccountId)
    {
        var workflowDefinitionStepBusinessLogic = new WorkflowDefinitionStepBusinessLogic(_context, _businessValidationResults);
        var workflowInstanceStepBusinessLogic = new WorkflowInstanceStepBusinessLogic(_context, _businessValidationResults);
        var workflowInstanceStepStatusBusinessLogic = new WorkflowInstanceStepStatusBusinessLogic(_context, _businessValidationResults, _cacheService);


        var currentWorkflowInstanceStep = workflowInstanceStepBusinessLogic.Get(moveForwardWorkflowContainer.CurrentStepId, operatingUserAccountId) as WorkflowInstanceStep;
        if (currentWorkflowInstanceStep == null) return false;

        var workflowDefinitionStep = workflowDefinitionStepBusinessLogic.Get(currentWorkflowInstanceStep.WorkflowDefinitionStepID, operatingUserAccountId) as WorkflowDefinitionStep;

        currentWorkflowInstanceStep.WorkflowStepStatusID = workflowInstanceStepStatusBusinessLogic.GetStepStatusByCode(WorkflowStepStatusCodes.Pending);
        currentWorkflowInstanceStep.StepComment = moveForwardWorkflowContainer.Comment;
        currentWorkflowInstanceStep.AttachmentFilePath = moveForwardWorkflowContainer.AttachmentPath;
        currentWorkflowInstanceStep.StartDate = null;

        workflowInstanceStepBusinessLogic.ValidateAndPerformSave(currentWorkflowInstanceStep, operatingUserAccountId);

        return true;
    }

    public WorkflowInstance CancelWorkflow(int instanceId, int operatingUserAccountId)
    {
        var workflowInstanceBusinessLogic = new WorkflowInstanceBusinessLogic(_context, _businessValidationResults);
        var workflowInstanceStepBusinessLogic = new WorkflowInstanceStepBusinessLogic(_context, _businessValidationResults);
        var workflowInstanceStatusBusinessLogic = new WorkflowInstanceStatusBusinessLogic(_context, _businessValidationResults, _cacheService);
        var workflowInstanceStepStatusBusinessLogic = new WorkflowInstanceStepStatusBusinessLogic(_context, _businessValidationResults, _cacheService);


        WorkflowInstanceStep workflowInstanceStep = GetActiveStep(instanceId);
        workflowInstanceStep.WorkflowStepStatusID = workflowInstanceStepStatusBusinessLogic.GetStepStatusByCode(WorkflowStepStatusCodes.Completed);
        workflowInstanceStep.TerminatedDate = DateTime.Now;// new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);


        workflowInstanceStepBusinessLogic.ValidateAndPerformSave(workflowInstanceStep, operatingUserAccountId);

        var instance = GetInstanceById(instanceId, operatingUserAccountId) as WorkflowInstance;

        instance.CompletedDate = DateTime.Now;// new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
        instance.WorkflowStatusID = workflowInstanceStatusBusinessLogic.GetInstanceStatusByCode(WorkflowStatusCodes.Terminated);

        workflowInstanceBusinessLogic.ValidateAndPerformSave(instance, operatingUserAccountId);
        return instance;
    }


    public List<BaseEntity>? GetWorkflowInstanceTrail(int instanceId, int operatingUserAccountId)
    {
        WorkflowInstanceBusinessLogic workflowInstanceBusinessLogic = new WorkflowInstanceBusinessLogic(_context, _businessValidationResults);

        //TODO: check if user has steps belong to requested instance as creator or owner in


        var steps = workflowInstanceBusinessLogic.GetInstanceTrail(instanceId);
        if (steps == null || steps.Count == 0)
            return null;

        steps = steps.Select(step =>
        {
            // Still under waiting status
            if (string.IsNullOrEmpty(step.AssignedTo))
            {
                step.AssignedTo = "لم يتم استلامها بعد";
                step.StartDate = "-";
            }
            else
            {
                if (string.IsNullOrEmpty(step.StartDate))
                    step.StartDate = "لم يتم العمل عليها بعد";
                else
                {
                    if (string.IsNullOrEmpty(step.StepComment))
                        step.StepComment = "لا يوجد تعليق";

                    step.StepComments = this.GetWorkflowInstanceStepComments(step.WorkflowInstanceStepID,operatingUserAccountId) ;

                    if (step.StepComments != null && step.StepComments.Count>0)
                    {
                        step.StepComment = $"<button id='showStepComments{step.WorkflowInstanceStepID}' class=' dld-btn dld-btn-primary dld-btn-sm btn-primary-gradient' onclick='openModal({step.WorkflowInstanceStepID});' type='button' data-value='{step.WorkflowInstanceStepID}' >عرض الملاحظات</button>";

                    }
                    if (!string.IsNullOrEmpty(step.AttachmentFilePath))
                        step.AttachmentFilePath = $"<button id='downloadtrailFile{step.WorkflowInstanceStepID}' class=' dld-btn dld-btn-primary dld-btn-sm btn-primary-gradient' onclick='downlaodTrailFile(this);' type='button' value-data='{step.WorkflowInstanceStepID}' data-value='{step.WorkflowInstanceStepID}'>تحميل المرفق</button>";
                    else
                        step.AttachmentFilePath = "لا يوجد مرفقات";
                }

            }
            return step;

        }).ToList();

        return steps.ToList<BaseEntity>();

    }


    public List<BaseEntity>? GetWorkflowInstanceStatusWizard(int instanceId, int operatingUserAccountId)
    {
        WorkflowInstanceBusinessLogic workflowInstanceStepBusinessLogic = new WorkflowInstanceBusinessLogic(_context, _businessValidationResults);

        var results = workflowInstanceStepBusinessLogic
                    .GetInstanceStatusWizard(instanceId);

        if (results == null || results.Count == 0)
            return null;


        results.Last().LastStep = "LastStepWizard";

        var activeStep = results.SingleOrDefault(s => s.IsCurrent == 1);
        if (activeStep == null)
            return results.ToList<BaseEntity>();

        activeStep.ActiveCssClass = "active";
        if(activeStep.StageStepStatusCode == WorkflowStatusCodes.Completed)
        {
            activeStep.StageStatusIcon = "<i class='bx bx-check-double'></i>";
        }
        else if (activeStep.StageStepStatusCode == WorkflowStatusCodes.Terminated)
        {
            activeStep.StageStatusIcon = "<i class='bx bx-x'></i>";
        }
        else
        {
            if (activeStep.StageStepOwnerAccountID == null)
            {
                activeStep.StageStatusIcon = "<i class='bx bxs-hourglass'></i>";
                activeStep.StageStatusText = "بانتظار الاستلام";
            }
            else
            {
                if (activeStep.StageStepStartDate == null)
                {
                    activeStep.StageStatusIcon = "<i class='bx bx-tag-alt'></i>";
                    activeStep.StageStatusText = "لم يتم البدء";
                }
                else
                {
                    activeStep.StageStatusIcon = "<i class='bx bx-flag'></i>";
                    activeStep.StageStatusText = "جاري العمل";

                }
            }
        }
      
        foreach (var result in results)
        {
            if (string.IsNullOrEmpty(result.StageIcon))
                result.StageIcon = "bx bx-list-check";
            if (result.WorkflowDefinitionStageID < activeStep.WorkflowDefinitionStageID)
            {
                result.ActiveCssClass = "active";
                result.StageStatusIcon = "<i class='bx bx-check-double'></i>";
            }
            if (result.WorkflowDefinitionStageID > activeStep.WorkflowDefinitionStageID)
            {
                result.StageStatusIcon = "";
                result.StageStatusText = "";
            }
        }
        return results.ToList<BaseEntity>();
    }


    public BaseEntity GetWorkflowDefinitionStep(int definitionStepId, int operatingUserAccountId)
    {
        WorkflowDefinitionStepBusinessLogic workflowDefinitionStepBusinessLogic = new(_context, this._businessValidationResults);
        return workflowDefinitionStepBusinessLogic.Get(definitionStepId, operatingUserAccountId);
    }

    public BaseEntity GetWorkflowInstance(int workflowInstanceId, int operatingUserAccountId)
    {
        WorkflowInstanceBusinessLogic workflowInstanceBusinessLogic = new(_context, this._businessValidationResults);
        return workflowInstanceBusinessLogic.Get(workflowInstanceId, operatingUserAccountId);
    }

    public BaseEntity GetActiveInstanceByBusinessEntityId(int businessEntityId,string businessTypeCode, int operatingUserAccountId) 
    {
        WorkflowInstanceBusinessLogic workflowInstanceBusinessLogic = new(_context, this._businessValidationResults);
        return workflowInstanceBusinessLogic.GetActiveInstanceByBusinessEntityId(businessEntityId, businessTypeCode, operatingUserAccountId);
    }


    public BaseEntity ConvertToWorkflowInstanceModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        WorkflowInstanceStepBusinessLogic workflowInstanceStepBusinessLogic = new WorkflowInstanceStepBusinessLogic(_context, _businessValidationResults);
        return workflowInstanceStepBusinessLogic.ConvertToModel(formContent, formCode, objectId, operatingUserAccountId);
    }

    public int GetStageSortOrderByStageId(int stageId, int operatingUserAccountId)
    {
        var workflowInstanceStepBusinessLogic = new WorkflowInstanceStepBusinessLogic(_context, _businessValidationResults);
        return workflowInstanceStepBusinessLogic.GetStageSortOrderByStageId(stageId, operatingUserAccountId);
    }

    public string GetWorkflowDefinitionById(int definistionId, int operatingUserAccountId)
    {
        var workflowInstanceStepBusinessLogic = new WorkflowDefinitionBusinessTypeBusinessLogic(_context, _businessValidationResults);
        return workflowInstanceStepBusinessLogic.GetWorkflowDefinitionById(definistionId);
    }

    public List<BaseEntity>? GetWorkflowInstanceStepComments(int workflowInstanceStepId,int operatingUserAccountId)
    {
        WorkflowInstanceStepCommentBusinessLogic workflowInstanceStepCommentBusiness = new WorkflowInstanceStepCommentBusinessLogic(_context, _businessValidationResults);
        return workflowInstanceStepCommentBusiness.GetByWorkflowInstanceStepID(workflowInstanceStepId,operatingUserAccountId);
    }
}
