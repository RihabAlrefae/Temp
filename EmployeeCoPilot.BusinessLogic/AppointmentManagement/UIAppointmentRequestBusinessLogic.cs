using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.DTOs;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Appointments;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.BusinessLogic.AppointmentManagement
{
    public class UIAppointmentRequestBusinessLogic : UIBusinessLogicBaseClass
    {
        public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
        {
            if (baseEntity == null)
            {
                return formHTML;
            }


            if (formCode == ObjectsContants.APPOINTMENT_REQUESTS_LIST)
            {
                // Try to cast to InspectionVisitRequestsResult
                // TODO: 
                
            }
            else if (formCode == ObjectsContants.APPOINTMENT_REQUEST_DETAILS)
            {
                // First check for WorkflowInstanceStatusWizardStoredProcedureResult
                if (baseEntity is WorkflowInstanceStatusWizardStoredProcedureResult) // No need for variable if only checking type
                {
                    formHTML = RemoveControlByAttributeValue(formHTML, "id", "LastStepWizard");
                }

                else if(baseEntity is VW_APPOINTMENT appointment)
                {

                }

                else if (baseEntity is WorkflowInstanceStep workflowInstanceStep)
                {
                    if (workflowInstanceStep.WorkflowStatusCode == WorkflowStatusCodes.Completed)
                    {
                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "RequestCard");
                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "RequestCancelledAlert");
                    }
                    else if (workflowInstanceStep.WorkflowStatusCode == WorkflowStatusCodes.Terminated)
                    {
                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "RequestCard");
                    }
                    else
                    {

                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "RequestCancelledAlert");
                        if (workflowInstanceStep.StepCode == AppointmentServiceStepCodes.APPOINTMENT_REQUEST_REVIEW)
                        {
                            if (workflowInstanceStep.OwnerUserAccountID != operatingUserAccountId)
                            {
                                formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnApprove");
                            }

                            formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnStart");
                            formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnStartRealAction");
                        }
                        else if(workflowInstanceStep.StepCode == AppointmentServiceStepCodes.APPOINTMENT_REQUEST_DELEGATION)
                        {
                            if (workflowInstanceStep.OwnerUserAccountID != operatingUserAccountId)
                            {
                                formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnApprove");
                            }

                            formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnDelegate");
                            formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnDelegateRealAction");
                            formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnStart");
                            formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnStartRealAction");
                        }
                        else if (workflowInstanceStep.StepCode == AppointmentServiceStepCodes.APPOINTMENT_VISIT_COMPLETION)
                        {
                            formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnApprove");
                            formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnDelegate");
                            formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnDelegateRealAction");
                        }
                    }
                }
            }

            return formHTML;
        }
        public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            WorkflowInstanceStep workflowInstanceStep = baseEntity as WorkflowInstanceStep;

            if (workflowInstanceStep != null)
            {
                workflowInstanceStep.StepComment = GetFieldValue(formContent, "divStepCommentSection", "txtStepComment", "", typeof(string)) as string;
                workflowInstanceStep.AttachmentFilePath = GetFieldValue(formContent, "divStepCommentSection", "uplAttachmentFile", "", typeof(string)) as string;
            }
            return workflowInstanceStep;
        }
    }
}
