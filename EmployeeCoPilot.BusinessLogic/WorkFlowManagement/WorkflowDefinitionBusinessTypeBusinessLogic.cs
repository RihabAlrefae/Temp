using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.WorkflowManagement;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.BusinessLogic.WorkFlowManagement;

internal class WorkflowDefinitionBusinessTypeBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{

    internal WorkflowDefinitionBusinessTypeBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults) { }
    public BaseEntity CreateBusinessEntity()
    {
        throw new NotImplementedException();
    }

    public int GetDefinitionBusinessTypeIdByCode(string businessTypeCode)
    {
        var workflowDefinitionBusinessTypeDataAccess = new WorkflowDefinitionBusinessTypeDataAccess(Context);
        return workflowDefinitionBusinessTypeDataAccess.GetDefinitionBusinessTypeIdByCode(businessTypeCode);
    }

    public int GetDefinitionId(int definitionBusinessTypeId)
    {
        var workflowDefinitionBusinessTypeDataAccess = new WorkflowDefinitionBusinessTypeDataAccess(Context);
        return workflowDefinitionBusinessTypeDataAccess.GetDefinitionId(definitionBusinessTypeId);

    }
    public string GetWorkflowDefinitionById(int definistionId)
    {

        var workflowDefinitionBusinessTypeDataAccess = new WorkflowDefinitionBusinessTypeDataAccess(Context);
        return workflowDefinitionBusinessTypeDataAccess.GetWorkflowDefinitionById(definistionId);
    }

}
