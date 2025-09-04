using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement;

public class WorkflowDefinitionNextStepDataAccess : BaseDataAccess
{
    public WorkflowDefinitionNextStepDataAccess(AppDbContext context) : base(context)
    {
    }

    public BaseEntity? GetNextStepDefnition(int fromStepId, string actionCode)
    {
        return Context.WorkflowDefinitionNextSteps
            .FirstOrDefault(n => n.WorkflowDefintionFromStepID == fromStepId && (actionCode == null || n.BusinessAction == null || n.BusinessAction == actionCode));
    }

}
