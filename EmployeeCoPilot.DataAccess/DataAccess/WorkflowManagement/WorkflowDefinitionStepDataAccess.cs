using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;

namespace EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement;

public class WorkflowDefinitionStepDataAccess : BaseDataAccess
{
    public WorkflowDefinitionStepDataAccess(AppDbContext context) : base(context)
    {
    }

    public WorkflowDefinitionStep GetStartStep(int definitionId)
    {
        return Context.WorkflowDefinitionSteps
            .FirstOrDefault(s => s.WorkflowDefinitionID == definitionId && s.IsStart);
    }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        return Context.WorkflowDefinitionSteps.FirstOrDefault(record => record.WorkflowDefinitionStepID == id);
    }

}
