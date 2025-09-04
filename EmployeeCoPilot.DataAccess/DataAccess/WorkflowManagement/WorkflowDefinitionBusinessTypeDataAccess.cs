using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;

namespace EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement;

public class WorkflowDefinitionBusinessTypeDataAccess : BaseDataAccess
{

    public WorkflowDefinitionBusinessTypeDataAccess(AppDbContext context) : base(context)
    {
    }

    public int GetDefinitionBusinessTypeIdByCode(string definitionCode)
    {
        return (from dbt in Context.WorkflowDefinitionBusinessTypes
                join bt in Context.WorkflowDefinitions on dbt.WorkflowDefinitionID equals bt.WorkflowDefinitionID
                where bt.Code == definitionCode
                      && dbt.IsActive == true
                      && bt.IsActive == true
                select dbt.WorkflowDefinitionBusinessTypeID).FirstOrDefault();
    }

    public int GetDefinitionId(int definitionBusinessTypeId)
    {
        return Context.WorkflowDefinitionBusinessTypes
            .Where(dbt => dbt.WorkflowDefinitionBusinessTypeID == definitionBusinessTypeId && dbt.IsActive)
            .Select(dbt => dbt.WorkflowDefinitionID)
            .FirstOrDefault();
    }

    public string GetWorkflowDefinitionById(int definistionId)
    {
        return Context.WorkflowDefinitions
            .Where(dbt => dbt.WorkflowDefinitionID == definistionId )
            .Select(dbt => dbt.Code)
            .FirstOrDefault();
    }
}
