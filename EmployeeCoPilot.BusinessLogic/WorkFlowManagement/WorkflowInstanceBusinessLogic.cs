using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;

namespace EmployeeCoPilot.BusinessLogic.WorkFlowManagement;

internal class WorkflowInstanceBusinessLogic : BaseBusinessLogic
{
    internal WorkflowInstanceBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults) { }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        return base.GetAll(operatingUserAccountId);
    }
    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        WorkflowInstanceDataAccess entityDataAccess = new WorkflowInstanceDataAccess(Context);

        var createdEntity = entityDataAccess.Save(entity, operatingUserAccountId) as WorkflowInstance;

        return createdEntity;
    }
    public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        return base.ConvertToModel(formContent, formCode, objectId, operatingUserAccountId);
    }

    public override BaseEntity? Get(int id, int operatingUserAccountId)
    {
        WorkflowInstanceDataAccess entityDataAccess = new WorkflowInstanceDataAccess(Context);

        return entityDataAccess.Get(id, operatingUserAccountId);
    }
    public BaseEntity? GetActiveInstanceByBusinessEntityId(int businessEntityId, string? businessTypeCode, int operatingUserAccountId)
    {
        WorkflowInstanceDataAccess entityDataAccess = new WorkflowInstanceDataAccess(Context);

        return entityDataAccess.GetActiveInstanceByBusinessEntityId(businessEntityId, businessTypeCode, operatingUserAccountId);
    }

    public BaseEntity GetByStep(BaseEntity step, int operatingUserAccountId)
    {
        var stepObj = step as WorkflowInstanceStep;
        WorkflowInstanceDataAccess entityDataAccess = new WorkflowInstanceDataAccess(Context);

        return entityDataAccess.Get(stepObj.WorkflowInstanceID, operatingUserAccountId);
    }


    public List<WorkflowInstanceStep> GetInstanceStpes(int instanceId)
    {
        WorkflowInstanceDataAccess workflowInstanceDataAccess = new WorkflowInstanceDataAccess(Context);
        var results = workflowInstanceDataAccess.GetInstanceSteps(instanceId);
        return results;
    }
    public List<WorkflowInstanceStatusWizardStoredProcedureResult> GetInstanceStatusWizard(int instanceId)
    {
        WorkflowInstanceDataAccess workflowInstanceDataAccess = new WorkflowInstanceDataAccess(Context);
        var results = workflowInstanceDataAccess.GetInstanceStatusWizard(instanceId);
        return results;
    }

    public List<VW_SERVICE_CATALOGUE_REQUEST_TRAIL> GetInstanceTrail(int instanceId)
    {
        WorkflowInstanceDataAccess entityDataAccess = new WorkflowInstanceDataAccess(Context);

        return entityDataAccess.GetInstanceTrail(instanceId);
    }

}
