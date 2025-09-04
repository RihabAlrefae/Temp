using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;

namespace EmployeeCoPilot.BusinessLogic.WorkFlowManagement
{
    public class UIWorkflowInstanceStepCommentBusinessLogic : UIBusinessLogicBaseClass
    {

        public UIWorkflowInstanceStepCommentBusinessLogic(AppDbContext appContext, List<BusinessValidationResult> businessValidationResults)
        {
            Context = appContext;
            businessValidationResults = BusinessValidationResult;
        }

        public UIWorkflowInstanceStepCommentBusinessLogic() : base() { }

        public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            WorkflowInstanceStepComment workflowInstanceStep = baseEntity as WorkflowInstanceStepComment;

            if (workflowInstanceStep != null)
            {

                workflowInstanceStep.WorkflowInstanceStepCommentText = GetFieldValue(formContent, "divStepCommentGrid", "", "WorkflowInstanceStepCommentText", typeof(string)) as string;

            }
            return workflowInstanceStep;
        }

    }
}
