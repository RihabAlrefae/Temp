using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement;
using EmployeeCoPilot.DataAccess.DTO;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using Microsoft.IdentityModel.Tokens;

namespace EmployeeCoPilot.BusinessLogic.WorkFlowManagement;

internal class WorkflowInstanceStepBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    internal WorkflowInstanceStepBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {

    }

    public WorkflowInstanceStep? GetActiveStep(int instanceId, int operatingUserAccountId)
    {
        var workflowInstanceStepDataAccess = new WorkflowInstanceStepDataAccess(Context);

        var workflowInstanceStep = workflowInstanceStepDataAccess.GetActiveStep(instanceId) as WorkflowInstanceStep;

        return workflowInstanceStep;
    }

    public WorkflowInstanceStep? GetPreviousActiveStep(int instanceId)
    {
        var workflowInstanceBusinessLogic = new WorkflowInstanceBusinessLogic(Context, BusinessValidationResults);
        var workflowInstanceStepDataAccess = new WorkflowInstanceStepDataAccess(Context);
        
        var instnaceSteps = workflowInstanceBusinessLogic.GetInstanceStpes(instanceId);
        var activeStep = workflowInstanceStepDataAccess.GetActiveStep(instanceId) as WorkflowInstanceStep;
        if(activeStep == null) 
            return null;
        if (instnaceSteps.IndexOf(activeStep) == 0)
            return null;
        
        var activeStepIndex = instnaceSteps.IndexOf(activeStep);
        return instnaceSteps.ElementAtOrDefault(activeStepIndex - 1);
        
    }


    public WorkflowInstanceStep? GetInstanceLastStep(int instanceId, int operatingUserAccountId)
    {
        var workflowInstanceStepDataAccess = new WorkflowInstanceStepDataAccess(Context);

        var workflowInstanceStep = workflowInstanceStepDataAccess.GetInstanceLastStep(instanceId) as WorkflowInstanceStep;

        return workflowInstanceStep;
    }

    public WorkflowInstanceStep? GetLastCompletedStepByInstanceId(int instanceId, int operatingUserAccountId)
    {
        var workflowInstanceStepDataAccess = new WorkflowInstanceStepDataAccess(Context);

        var workflowInstanceStep = workflowInstanceStepDataAccess.GetLastCompletedStepByInstanceId(instanceId) as WorkflowInstanceStep;

        return workflowInstanceStep;
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        WorkflowInstanceStepDataAccess entityDataAccess = new WorkflowInstanceStepDataAccess(Context);

        var createdEntity = entityDataAccess.Save(entity, operatingUserAccountId) as WorkflowInstanceStep;

        return createdEntity;
    }
    public override BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData)
    {
        WorkflowInstanceStep newEntity = new WorkflowInstanceStep();

        return newEntity;
    }

    public override BaseEntity? Get(int id, int operatingUserAccountId)
    {
        WorkflowInstanceStepDataAccess entityDataAccess = new WorkflowInstanceStepDataAccess(Context);

        return entityDataAccess.Get(id, operatingUserAccountId);
    }

    public  BaseEntity PickStep(BaseEntity stepBase, int operatingUserAccountId)
    {
        var step = stepBase as WorkflowInstanceStep;
        step.OwnerUserAccountID = operatingUserAccountId;
        step.StartDate = DateTime.Now;
        return step;
    }


    public  BaseEntity StartWorkingOnStep(BaseEntity stepBase)
    {
        var step = stepBase as WorkflowInstanceStep;
        step.StartDate = DateTime.Now;
        return step;
    }


    public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        WorkflowInstanceStep workflowInstanceStep = null;

        if (!string.IsNullOrWhiteSpace(objectId) && int.Parse(objectId) != 0)
        {
            workflowInstanceStep = this.Get(int.Parse(objectId), operatingUserAccountId) as WorkflowInstanceStep;
        }
        else
        {
            Dictionary<string, object> additionalData = new Dictionary<string, object>();

            workflowInstanceStep = InitializeNewEntity(operatingUserAccountId, additionalData) as WorkflowInstanceStep;
        }

        if (!string.IsNullOrEmpty(objectId) && int.Parse(objectId) != 0)
        {
            workflowInstanceStep.WorkflowInstanceStepID = int.Parse(objectId);
        }
        // TODO: Move Out UI Business Logic .. it is General and 
        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(CacheServiceHelper.ObjectsContants.WORKFLOW_STEP_ACTION_FORM, this.Context, this.BusinessValidationResults);

        uibusinessLogicBaseClass.ConvertToModel(workflowInstanceStep, formContent, formCode, objectId, operatingUserAccountId);

        return workflowInstanceStep;
    }

    public override List<BusinessValidationResult> ValidateBeforeSave(BaseEntity entity, int operatingUserAccountId)
    {
        var workflowInstanceStep = entity as WorkflowInstanceStep;
        if(workflowInstanceStep != null && workflowInstanceStep.OperationType == WorkFlowStepActions.CANCEL_STEP && workflowInstanceStep.StepComment.IsNullOrEmpty())
        {
            //return new List<BusinessValidationResult>()
            //{
            //    new BusinessValidationResult()
            //    {
            //        ValidationType = ValidationResultType.Error,
            //        ValidationCode = "ERROR_CANCELD_WORKFLOW_STEP_NOTE_REQUIRED",
            //        LocalizedNeeded = true,
            //        ValidationText = "حقل الملاحظات إلزامي، الرجاء إدخال سبب الإلغاء.",
            //    }
            //};
        }
        return new List<BusinessValidationResult>();
    }
    public int GetStageSortOrderByStageId(int stageId, int operatingUserAccountId)
    {
        var workflowInstanceStepDataAccess = new WorkflowInstanceStepDataAccess(Context);
        return workflowInstanceStepDataAccess.GetStageSortOrderByStageId(stageId, operatingUserAccountId)?? 0;
    }
    public BaseEntity CreateBusinessEntity()
    {
        return new WorkflowInstanceStep();
    }
}
