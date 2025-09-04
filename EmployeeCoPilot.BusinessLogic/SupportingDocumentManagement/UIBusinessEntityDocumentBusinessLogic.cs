using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.CareerPathManagement;
using EmployeeCoPilot.BusinessLogic.ServiceCatalogueManagement;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement.Engine;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;
using EmployeeCoPilot.DataAccess.Models.ServiceCatalogue;
using EmployeeCoPilot.DataAccess.Models.SupportingDocuments;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.BusinessLogic.SupportingDocumentManagement;

public class UIBusinessEntityDocumentBusinessLogic : UIBusinessLogicBaseClass
{
    public UIBusinessEntityDocumentBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {
    }

    public UIBusinessEntityDocumentBusinessLogic()
    {
    }

    public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        BusinessEntityDocument businessEntityDocument = baseEntity as BusinessEntityDocument;

       // businessTaskExtraField.BusinessEntityID = GetFieldValue(formContent, "divServiceSupportingDocuments", "", "SupportingDocumentID", typeof(int?)) as int?;
        businessEntityDocument.SupportingDocumentID = GetFieldValue(formContent, "divServiceSupportingDocuments", "", "SupportingDocumentID", typeof(int?)) as int?;
        businessEntityDocument.DocumentPath = GetFieldValue(formContent, "divServiceSupportingDocuments", "supportingDocumentPathHidden", "", typeof(string)) as string;

        return businessEntityDocument;
    }
    public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
    {
        
        return formHTML;
    }

    public string AdjustFormToPermissions(string formHTML, BaseEntity workflowInstanceStep, BaseEntity serviceCatalogueItem, UserAccount operatingUserAccount)
    {
        var workflowInstanceStepItem = workflowInstanceStep as WorkflowInstanceStep;
        var serviceCatalogue = serviceCatalogueItem as ServiceCatalogueItem;

        if (workflowInstanceStepItem == null || serviceCatalogue == null)
            return formHTML;

        using (UserInSystemRoleBusinessLogic userInSystemRoleBusinessLogic = new UserInSystemRoleBusinessLogic(Context, BusinessValidationResult))
        {
            List<BaseEntity> userRoles = userInSystemRoleBusinessLogic.GetRolesByUserAccountId(operatingUserAccount.GetIdentity(), operatingUserAccount.GetIdentity());

            bool userIsSP = userInSystemRoleBusinessLogic.UserHasRole(userRoles, ServiceCardWorkflowDefinitionStarterCodes.SERVICE_PIONEER, operatingUserAccount.GetIdentity());

            var workflowEngine = new WorkflowEngine(this.Context, this.BusinessValidationResult);
            var workflowDefinitionStep = workflowEngine.GetWorkflowDefinitionStep(workflowInstanceStepItem.WorkflowDefinitionStepID, operatingUserAccount.GetIdentity()) as WorkflowDefinitionStep;

            var organizationDepartmentBusinessLogic = new OrganizationDepartmentBusinessLogic(Context, BusinessValidationResult);
            var department = organizationDepartmentBusinessLogic.Get((int)serviceCatalogue.BusinessOwnerID, operatingUserAccount.GetIdentity()) as OrganizationDepartment;

            bool isSameDepartment = operatingUserAccount.DepartmentID == serviceCatalogue.BusinessOwnerID;
            bool isManager = department?.ManagerUserID == operatingUserAccount.GetIdentity();

            bool userHasPermission = userIsSP || isSameDepartment || isManager;
            bool isActiveStep = workflowInstanceStepItem.WorkflowStepStatusID == 1;
            bool isDraftStep = workflowDefinitionStep.IsStart;

            bool isStepOwner = workflowInstanceStepItem.OwnerUserAccountID == operatingUserAccount.GetIdentity();

            // 🚫 UNAUTHORIZED Case
            if (!isActiveStep || !userHasPermission || (isDraftStep && !isStepOwner))
            {
                return "NOT_AUTHORIZED";
            }

            bool stepHasNoOwner = workflowInstanceStepItem.OwnerUserAccountID == null || workflowInstanceStepItem.OwnerUserAccountID == 0;
            bool isStepEditable = workflowInstanceStepItem.StartDate != null && !workflowDefinitionStep.IsEnd;

            // 🔒 READ-ONLY Case
            if ((isActiveStep && (stepHasNoOwner || !isStepOwner)) || !userHasPermission || !isStepEditable)
            {
                formHTML = RemoveControlByAttributeValue(formHTML, "type", "button");
                formHTML = RemoveControlByAttributeValue(formHTML, "id", "addNewRecord");
                formHTML = DisableControlByAttributeValue(formHTML, "class", "form-control");
                formHTML = DisableControlByAttributeValue(formHTML, "type", "checkbox");
                formHTML = RemoveControlByAttributeValue(formHTML, "data-found", "false");
                formHTML = RemoveControlByAttributeValue(formHTML, "id", "divactions");
                formHTML = RemoveControlByAttributeValue(formHTML, "id", "divactions_English");
                formHTML = RemoveControlByAttributeValue(formHTML, "id", "divStepCommentSection");
            }

            // ✅ FULL EDIT Case
            // No code change needed: default is full formHTML
        }

        return formHTML;
    }

    public string AdjustFormContentBasedOnServiceCatalogueItem(string formHTML, int serviceCatalogueItemId, string DetailCode, string relatedComponentUniqueId)
    {
        var editedFormHtml = formHTML;
        editedFormHtml = editedFormHtml.Replace("[THE_LOOKUP_VALUE]", DetailCode);
        editedFormHtml = editedFormHtml.Replace("[COMPONENT_UNIQUE_CODE]", relatedComponentUniqueId);

        var serviceCatalogueBusinessLogic = new ServiceCatalogueItemBusinessLogic(Context, BusinessValidationResult);
        var detailExcluded = serviceCatalogueBusinessLogic.GetServiceCatlogueItemDetailExclusionStatus(serviceCatalogueItemId, DetailCode);

        if (detailExcluded)
        {
            editedFormHtml = editedFormHtml.Replace("[ECLUDED_FROM_CARD_CHECK_VALUE]", "checked");
            editedFormHtml = DisableControlByAttributeValue(editedFormHtml, "class", "form-control");
            editedFormHtml = DisableControlByAttributeValue(editedFormHtml, "class", "btn");
            editedFormHtml = DisableControlByAttributeValue(editedFormHtml, "type", "button");
        }
        else
        {
            editedFormHtml = editedFormHtml.Replace("[ECLUDED_FROM_CARD_CHECK_VALUE]", "");
        }


        return editedFormHtml;
    }
}
