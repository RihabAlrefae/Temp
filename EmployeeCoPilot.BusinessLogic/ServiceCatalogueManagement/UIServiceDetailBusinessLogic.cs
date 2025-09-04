using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.CareerPathManagement;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement.Engine;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;
using EmployeeCoPilot.DataAccess.Models.ServiceCatalogue;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.BusinessLogic.ServiceCatalogueManagement;

public class UIServiceDetailBusinessLogic : UIBusinessLogicBaseClass
{
    public UIServiceDetailBusinessLogic()
    {

    }
    public UIServiceDetailBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    { }
    public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {

        ServiceDetail serviceDetail = baseEntity as ServiceDetail;

        serviceDetail.DetailTypeCode = GetFieldValue(formContent, formContent.ComponentContents.FirstOrDefault().ComponentUnqiueId, "", "DetailTypeCode", typeof(string)) as string;
        serviceDetail.Note = GetFieldValue(formContent, formContent.ComponentContents.FirstOrDefault().ComponentUnqiueId, "","Note", typeof(string)) as string;
        serviceDetail.ServiceDetailTypeID = GetFieldValue(formContent, formContent.ComponentContents.FirstOrDefault().ComponentUnqiueId, "", "ServiceDetailTypeID", typeof(int?)) as int?;
        serviceDetail.ServiceDetailDescriptionArabic = GetFieldValue(formContent, formContent.ComponentContents.FirstOrDefault().ComponentUnqiueId, "", "ServiceDetailDescriptionArabic", typeof(string)) as string;
        serviceDetail.ServiceDetailDescriptionEnglish = GetFieldValue(formContent, formContent.ComponentContents.FirstOrDefault().ComponentUnqiueId, "", "ServiceDetailDescriptionEnglish", typeof(string)) as string;

        return serviceDetail;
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
        }
        else
        {
            editedFormHtml = editedFormHtml.Replace("[ECLUDED_FROM_CARD_CHECK_VALUE]", "");
        }
        

        return editedFormHtml;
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

}