using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;

namespace EmployeeCoPilot.BusinessLogic.InspectionVisitManagement
{
    public class UIServiceCatalogueRequestBusinessLogic : UIBusinessLogicBaseClass
    {
        public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
        {
            formHTML = RemoveControlByAttributeValue(formHTML, "id", "mainFormContrainerActions");
            formHTML = RemoveControlByAttributeValue(formHTML, "id", "LastStepWizard");
           

            return formHTML;
        }
        public override string AdjustFormMainActionsToEntityStatus(string actionsHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
        {
            base.AdjustFormMainActionsToEntityStatus(actionsHTML, formCode, baseEntity, operatingUserAccountId);
            WorkflowInstanceStep workflowInstanceStep = baseEntity as WorkflowInstanceStep;
            if(workflowInstanceStep != null)
            {
                if (workflowInstanceStep.StartDate != null)
                {
                    actionsHTML = RemoveControlByAttributeValue(actionsHTML, "id", "btnPick");

                }
                if (workflowInstanceStep.OwnerUserAccountID != operatingUserAccountId)
                {
                    actionsHTML = RemoveControlByAttributeValue(actionsHTML, "id", "btnPick");

                }
            }
            return actionsHTML;
        }
        public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            return baseEntity;
        }

       
    }
}
