using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement;

public class WorkflowStatusDataAccess : BaseDataAccess
{
    public WorkflowStatusDataAccess(AppDbContext context) : base(context)
    {
    }

    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {

        return Context.WorkflowStatuses.ToList<BaseEntity>();
    }

    public int GetInstanceStatusByCode(string instanceStatusCode) 
    {
        return Context.WorkflowStatuses.Where(s => s.Code == instanceStatusCode && s.IsActive).Select(s => s.WorkflowStatusID).FirstOrDefault();

    }
}
