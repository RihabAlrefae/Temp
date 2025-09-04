using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement;

public class WorkflowStepStatusDataAccess : BaseDataAccess
{
    public WorkflowStepStatusDataAccess(AppDbContext context) : base(context)
    {
    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        return Context.WorkflowStepStatuses.ToList<BaseEntity>();
    }

    public int GetStepStatusByCode(string stepStatusCode)
    {
        return Context.WorkflowStepStatuses.Where(s => s.Code == stepStatusCode && s.IsActive).Select(s => s.WorkflowStepStatusID).FirstOrDefault();

    }
}
