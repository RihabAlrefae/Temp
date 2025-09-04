using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;

namespace EmployeeCoPilot.BusinessLogic.WorkFlowManagement;

internal class WorkflowDefinitionStepBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    internal WorkflowDefinitionStepBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults) { }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        WorkflowDefinitionStepDataAccess entityDataAccess = new WorkflowDefinitionStepDataAccess(Context);

        return entityDataAccess.Get(id, operatingUserAccountId);
    }

    public BaseEntity CreateBusinessEntity()
    {
        return new WorkflowDefinitionStep();
    }
    public WorkflowDefinitionStep GetStartStep(int definitionId)
    {
        var workflowDefinitionStepDataAccess = new WorkflowDefinitionStepDataAccess(Context);
        return workflowDefinitionStepDataAccess.GetStartStep(definitionId);
    }
}

