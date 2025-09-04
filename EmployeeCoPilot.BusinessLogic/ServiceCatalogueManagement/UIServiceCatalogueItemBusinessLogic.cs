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

public class UIServiceCatalogueItemBusinessLogic : UIBusinessLogicBaseClass
{
    public UIServiceCatalogueItemBusinessLogic(AppDbContext appContext, List<BusinessValidationResult> businessValidationResults) : base(appContext, businessValidationResults)
    {
    }

    public UIServiceCatalogueItemBusinessLogic()
    {
    }

    public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        ServiceCatalogueItem serviceCatalogueItem = baseEntity as ServiceCatalogueItem;

        serviceCatalogueItem.ServiceNameArabic = GetFieldValue(formContent, "divServiceDetails", "txtServiceName", "", typeof(string)) as string;

        serviceCatalogueItem.ServiceNameEnglish = GetFieldValue(formContent, "divServiceDetails", "txtServiceNameEnglish", "", typeof(string)) as string;

        serviceCatalogueItem.DescriptionArabic = GetFieldValue(formContent, "divServiceDetails", "txtServiceDescription", "", typeof(string)) as string;

        serviceCatalogueItem.DescriptionEnglish = GetFieldValue(formContent, "divServiceDetails", "txtServiceDescriptionEnglish", "", typeof(string)) as string;

        serviceCatalogueItem.BaseServiceID = (GetFieldValue(formContent, "divServiceDetails", "drpBaseServiceName", "", typeof(int?)) as int?).Value;

        serviceCatalogueItem.BusinessOwnerID = (GetFieldValue(formContent, "divServiceDetails", "drpBusinessOwners", "", typeof(int?)) as int?).Value;

        serviceCatalogueItem.ClassificationID = (GetFieldValue(formContent, "divServiceDetails", "drpServiceClassifications", "", typeof(int?)) as int?).Value;

        serviceCatalogueItem.TypeID = (GetFieldValue(formContent, "divServiceDetails", "drpServiceTypes", "", typeof(int?)) as int?).Value;

        serviceCatalogueItem.PackegeID = GetFieldValue(formContent, "divServiceDetails", "drpServicePackages", "", typeof(int?)) as int?;

        serviceCatalogueItem.ModeID = GetFieldValue(formContent, "divServiceDetails", "drpServiceModes", "", typeof(int?)) as int?;

        serviceCatalogueItem.AvgProcessingTimeID = GetFieldValue(formContent, "divServiceDetails", "drpAVGProcessingTimes", "", typeof(int?)) as int?;

        serviceCatalogueItem.ServingTimeID = GetFieldValue(formContent, "divServiceDetails", "drpServiceServingTimes", "", typeof(int?)) as int?;

        serviceCatalogueItem.IsCritical = (bool?)GetFieldValue(formContent, "divServiceDetails", "chkIsCritical", "", typeof(bool)) ?? false;

        return serviceCatalogueItem;
    }

    public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
    {
        formHTML = RemoveControlByAttributeValue(formHTML, "id", "mainFormContrainerActions");

            ServiceCatalogueItem serviceCatalogueItem = baseEntity as ServiceCatalogueItem;

            if (serviceCatalogueItem == null || serviceCatalogueItem.GetIdentity() == 0)
            {
                //new task
                formHTML = RemoveControlByAttributeValue(formHTML, "id", "divServiceRelation");
                formHTML = RemoveControlByAttributeValue(formHTML, "id", "divServiceFee");
                formHTML = RemoveControlByAttributeValue(formHTML, "id", "divServiceOutput");
                formHTML = RemoveControlByAttributeValue(formHTML, "id", "divServiceTerm");
                formHTML = RemoveControlByAttributeValue(formHTML, "id", "divServiceTermsAndCondition");
            }
            else
            {
            }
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
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "drpBaseServiceName");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "drpBusinessOwners");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "txtServiceDescription");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "txtServiceDescriptionEnglish");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "drpServiceClassifications");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "drpServiceTypes");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "drpServicePackages");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "drpServiceModes");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "drpAVGProcessingTimes");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "drpServiceServingTimes");
                    formHTML = DisableControlByAttributeValue(formHTML, "type", "checkbox");
                    formHTML = DisableControlByAttributeValue(formHTML, "type", "text");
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
