using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.BusinessLogic.WorkFlowManagement;

internal class WorkflowDefinitionNextStepBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    internal WorkflowDefinitionNextStepBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults) { }
    public BaseEntity CreateBusinessEntity()
    {
        throw new NotImplementedException();
    }

    public WorkflowDefinitionNextStep? GetNextStepDefinition(int fromStepId, string actionCode)
    {
        var workflowDefinitionNextStepDataAccess = new WorkflowDefinitionNextStepDataAccess(Context);
        var nextStepDefinition =  workflowDefinitionNextStepDataAccess.GetNextStepDefnition(fromStepId, actionCode) as WorkflowDefinitionNextStep;
        return nextStepDefinition;
    }
}
