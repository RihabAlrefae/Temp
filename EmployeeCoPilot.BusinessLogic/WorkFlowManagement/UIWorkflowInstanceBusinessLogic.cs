using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;

namespace EmployeeCoPilot.BusinessLogic.WorkFlowManagement;

public class UIWorkflowInstanceBusinessLogic : UIBusinessLogicBaseClass
{

    public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
    {
        WorkflowInstance workflowInstance = baseEntity as WorkflowInstance;
        if (workflowInstance != null)
        {
            WorkflowInstanceStepBusinessLogic workflowInstanceStepBusinessLogic = new WorkflowInstanceStepBusinessLogic(Context, BusinessValidationResult);
            WorkflowInstanceStep workflowInstanceStep = workflowInstanceStepBusinessLogic.GetActiveStep(workflowInstance.GetIdentity(), operatingUserAccountId);
            if (workflowInstanceStep != null)
            {

               

            }
        }
        return formHTML;
    }
}
