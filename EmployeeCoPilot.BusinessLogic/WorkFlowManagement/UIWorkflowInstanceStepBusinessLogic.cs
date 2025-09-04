using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement.Engine;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;

namespace EmployeeCoPilot.BusinessLogic.WorkFlowManagement
{
    public class UIWorkflowInstanceStepBusinessLogic : UIBusinessLogicBaseClass
    {

        public UIWorkflowInstanceStepBusinessLogic(AppDbContext appContext, List<BusinessValidationResult> businessValidationResults)
        {
            Context = appContext;
            businessValidationResults = BusinessValidationResult;
        }


        public UIWorkflowInstanceStepBusinessLogic() : base() { }

        public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            WorkflowInstanceStep workflowInstanceStep = baseEntity as WorkflowInstanceStep;

            if (workflowInstanceStep != null)
            {

                workflowInstanceStep.StepComment = GetFieldValue(formContent, "divStepCommentSection", "txtStepComment", "", typeof(string)) as string;
                workflowInstanceStep.AttachmentFilePath = GetFieldValue(formContent, "divStepCommentSection", "filePathHidden", "", typeof(string)) as string;

                //workflowInstanceStep.StepComments.Add

                if (CheckControlContentExistInFormContent(formContent, "txtOwnerUserAccountID"))
                {
                    workflowInstanceStep.OwnerUserAccountID = (GetFieldValue(formContent, "divStepCommentSection", "txtOwnerUserAccountID", "", typeof(int?)) as int?)!.Value;
                }

            }
            return workflowInstanceStep;
        }

        private bool CheckControlContentExistInFormContent(FormContent formContent, string fieldName)
        {
            if(formContent.ComponentContents!.FirstOrDefault() != null)
            {
                var controlContent = formContent.ComponentContents!.First().ControlContents.FirstOrDefault(cc => cc.ControlId == fieldName);
                if (controlContent == null)
                    return false;
                return true;
            }
            return false;

        }

        public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
        {
            var workflowInstanceStep = baseEntity as WorkflowInstanceStep;
            if (workflowInstanceStep != null)
            {

                var workflowEngine = new WorkflowEngine(this.Context, this.BusinessValidationResult);
                var workflowDefinitionStep = workflowEngine.GetWorkflowDefinitionStep(workflowInstanceStep.WorkflowDefinitionStepID, operatingUserAccountId) as WorkflowDefinitionStep;


                WorkflowInstance workflowInstance = workflowEngine.GetWorkflowInstance(workflowInstanceStep.WorkflowInstanceID, operatingUserAccountId) as WorkflowInstance;
                int sortOrder = workflowEngine.GetStageSortOrderByStageId(workflowDefinitionStep.WorkflowDefinitionStageID, operatingUserAccountId);
                if (sortOrder == 1 || (workflowDefinitionStep != null && workflowDefinitionStep.IsStart) ||( workflowInstanceStep.OwnerUserAccountID == workflowInstance.CreatedByUserAccountID && workflowInstance.CreatedByUserAccountID == operatingUserAccountId))
                {

                    formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnReturn");
                }
                if (workflowInstanceStep.OwnerUserAccountID != workflowInstance.CreatedByUserAccountID)
                {

                    formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnCancel");
                }
                if (workflowInstanceStep.OwnerUserAccountID == null || workflowInstanceStep.OwnerUserAccountID != operatingUserAccountId)
                {

                    formHTML = DisableControlByAttributeValue(formHTML, "id", "txtStepComment");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "uplAttachmentFile");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "filePathHidden");
                    formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnSaveAndSend");
                    formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnCancel");
                    formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnReturn");
                }

            }
            return formHTML;
        }
    }
}
