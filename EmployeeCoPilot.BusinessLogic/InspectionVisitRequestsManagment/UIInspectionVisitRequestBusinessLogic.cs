using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.DTOs;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.BusinessLogic.InspectionVisitManagement
{
    public class UIInspectionVisitRequestBusinessLogic : UIBusinessLogicBaseClass
    {
        public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
        {
            if (baseEntity == null)
            {
                return formHTML;
            }


            if (formCode == ObjectsContants.INSPECTION_VISIT_REQUESTS_LIST)
            {
                // Try to cast to InspectionVisitRequestsResult
                if (baseEntity is InspectionVisitRequestsResult requestResult)
                {
                    if (requestResult.WorkflowStepCode == InspectionVisitStepCodes.VISIT_SCHEDULED)
                    {
                        // Only remove if the owner is different from the operating user
                        if (requestResult.WorkflowStepOwnerUserAccountID != operatingUserAccountId)
                        {
                            formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnStart_" + requestResult.WorkflowInstanceID);
                        }
                    }
                }
            }
            else if (formCode == ObjectsContants.INSPECTION_VISIT_REQUEST_DETAILS)
            {
                // First check for WorkflowInstanceStatusWizardStoredProcedureResult
                if (baseEntity is WorkflowInstanceStatusWizardStoredProcedureResult) // No need for variable if only checking type
                {
                    formHTML = RemoveControlByAttributeValue(formHTML, "id", "LastStepWizard");
                }

                else if (baseEntity is VW_INSPECTION_VISIT inspectionVisit)
                {

                    if (inspectionVisit.CompletedDate != null)// Visit is completed
                    {
                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "visitDetailsEdit");
                    }
                    else if (inspectionVisit.LastStepCode == InspectionVisitStepCodes.VISIT_SCHEDULED)
                    {
                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "visitDetailsView");
                    }
                    else if (inspectionVisit.LastStepCode == InspectionVisitStepCodes.SITE_VISIT)
                    {
                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "visitDetailsEdit");
                    }
                    else
                    {
                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "visitDetailsEdit");
                    }

                }

                else if (baseEntity is InspectionVisitCriteriaDto criteria)
                {
                    if (criteria.LastCriteriaAssessmentValue == null)
                    {

                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "last-criteria-chart_" + criteria.InspectionVisitCriteriaID);
                        formHTML = RemoveControlByAttributeValue(formHTML, "for", "last-criteria-chart_" + criteria.InspectionVisitCriteriaID);
                    }

                    if (criteria.ComplianceTypeCode == "YES_NO")
                    {
                        formHTML = RemoveControlByAttributeValue(formHTML, "for", "RATE_" + criteria.InspectionVisitCriteriaID);
                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "RATE_" + criteria.InspectionVisitCriteriaID);

                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "ratingValue_" + criteria.InspectionVisitCriteriaID);
                        if (criteria.CriteriaValue == 5)
                            formHTML = RemoveControlByAttributeValue(formHTML, "id", "noValue_" + criteria.InspectionVisitCriteriaID);
                        else
                            formHTML = RemoveControlByAttributeValue(formHTML, "id", "yesValue_" + criteria.InspectionVisitCriteriaID);
                    }
                    else if (criteria.ComplianceTypeCode == "RATE")
                    {
                        formHTML = RemoveControlByAttributeValue(formHTML, "for", "YES_NO_" + criteria.InspectionVisitCriteriaID);
                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "YES_NO_" + criteria.InspectionVisitCriteriaID);
                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "yesValue_" + criteria.InspectionVisitCriteriaID);
                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "noValue_" + criteria.InspectionVisitCriteriaID);
                    }
                    if (criteria.IsFollowupVisit == true)
                    {
                        if (criteria.LastCriteriaAssessmentPercentage == "100")
                        {
                            formHTML = HideControlByAttributeValue(formHTML, "id", "divInpsectionVisitCriterias_" + criteria.InspectionVisitCriteriaID);

                        }
                    }
                    if (criteria.Attachments != null)
                    {
                        // there is document uploaded before then hide upload section
                        formHTML = HideControlByAttributeValue(formHTML, "id", "notUploadedAttachmentNoteSection_" + criteria.InspectionVisitCriteriaID);
                    }
                    else
                    {
                        // no document uploaded before then hide download section
                        formHTML = HideControlByAttributeValue(formHTML, "id", "downloadAttachmentSection_" + criteria.InspectionVisitCriteriaID);
                    }
                }

                else if (baseEntity is InspectionVisitCriteriaCategoryDto category)
                {
                    if (category.InspectionCategoryCriterias[0].IsFollowupVisit == true && category.LastCategoryAssessmentPercentage == "100.00")
                    {
                        formHTML = HideControlByAttributeValue(formHTML, "aria-controls", "criteriaCategory_" + category.InspectionCriteriaCategoryID);
                       // formHTML = HideControlByAttributeValue(formHTML, "id", "criteriaCategory_" + category.InspectionCriteriaCategoryID);

                    }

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
                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "RequestFinalizedAlert");
                    }
                    else
                    {

                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "RequestFinalizedAlert");
                        formHTML = RemoveControlByAttributeValue(formHTML, "id", "RequestCancelledAlert");
                        if (workflowInstanceStep.StepCode == InspectionVisitStepCodes.VISIT_SCHEDULED)
                        {
                            if (workflowInstanceStep.OwnerUserAccountID != operatingUserAccountId)
                            {
                                formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnStart");
                            }

                            formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnFinalize");
                            formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnFinalizeRealAction");
                        }
                        else if (workflowInstanceStep.StepCode == InspectionVisitStepCodes.SITE_VISIT) // Use else if if only one can be true
                        {
                            formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnStart");
                        }
                    }
                }
            }

            return formHTML;
        }

        public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            return baseEntity;
        }
    }
}
