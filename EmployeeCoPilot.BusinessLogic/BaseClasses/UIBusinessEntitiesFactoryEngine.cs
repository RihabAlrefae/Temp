using EmployeeCoPilot.BusinessLogic.BusinessRequirementManagement;
using EmployeeCoPilot.BusinessLogic.InspectionVisitManagement;
using EmployeeCoPilot.BusinessLogic.CareerPathManagement;
using EmployeeCoPilot.BusinessLogic.ServiceCatalogueManagement;
using EmployeeCoPilot.BusinessLogic.SupportingDocumentManagement;
using EmployeeCoPilot.BusinessLogic.UserManagement;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.BusinessLogic.AppointmentManagement;

namespace EmployeeCoPilot.BusinessLogic.BaseClasses
{
    public class UIBusinessEntitiesFactoryEngine
    {
        public UIBusinessEntitiesFactoryEngine() { }

        public UIBusinessLogicBaseClass GetUIBusinessEntityFactory(string entityCode, AppDbContext Context,
            List<BusinessValidationResult> BusinessValidationResult)
        {

            switch (entityCode)
            {
                case CacheServiceHelper.ObjectsContants.USER_PROFILE:
                case CacheServiceHelper.ObjectsContants.USER_PROFILE_EDIT:
                    return new UIUserAccountBusinessLogic();
                case CacheServiceHelper.ObjectsContants.BUSINESS_TASKS_LIST:
                    return new UIBusinessTaskBusinessLogic();
                case CacheServiceHelper.ObjectsContants.BUSINESS_TASK_EDIT:
                    return new UIBusinessTaskBusinessLogic();
                case CacheServiceHelper.ObjectsContants.SYSTEM_ERROR:
                case CacheServiceHelper.ObjectsContants.ACCESS_DENIED:
                    return new UIExceptionLogBusinessLogic();
                case CacheServiceHelper.ObjectsContants.BUSINESS_TASK_EXTRA_FIELD:
                    return new UIBusinessTaskExtraFieldBusinessLogic();
                case CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_EDIT:
                    return new UIBusinessRequirementBusinessLogic();
                case CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_REASON:
                    return new UIBusinessRequirementReasonBusinessLogic();
                case CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_DOMAIN:
                    return new UIBusinessRequirementDomainBusinessLogic();
                case CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_OBJECTIVE:
                    return new UIBusinessRequirementObjectiveBusinessLogic();
                case CacheServiceHelper.ObjectsContants.SERVICE_CATALOGUE_LIST:
                    return new UIServiceCatalogueItemBusinessLogic();
                case CacheServiceHelper.ObjectsContants.SERVICE_CARD_EDIT:
                    return new UIServiceCatalogueItemBusinessLogic();
                case CacheServiceHelper.ObjectsContants.SERVICE_CATALOGUE_REQUEST_LIST:
                case CacheServiceHelper.ObjectsContants.SERVICE_CATALOGUE_REQUEST_DETAILS:
                    return new UIServiceCatalogueRequestBusinessLogic();
                case CacheServiceHelper.ObjectsContants.SERVICE_CATALOGUE_ITEM_DETAIL:
                    return new UIServiceDetailBusinessLogic();
                case CacheServiceHelper.ObjectsContants.SERVICE_CATALOGUE_ITEM_RELATION:
                    return new UIServiceRelationBusinessLogic();
                case CacheServiceHelper.ObjectsContants.WORKFLOW_STEP_ACTION_FORM:
                    return new UIWorkflowInstanceStepBusinessLogic();
                case CacheServiceHelper.ObjectsContants.BUSINESS_ENTITY_DOCUMENT:
                    return new UIBusinessEntityDocumentBusinessLogic();
                case CacheServiceHelper.ObjectsContants.INSPECTION_VISITS_LIST:
                case CacheServiceHelper.ObjectsContants.INSPECTION_VISIT_EDIT:
                    return new UIInspectionVisitBusinessLogic();
                case CacheServiceHelper.ObjectsContants.INSPECTION_VISIT_CRITERIA:
                    return new UIInspectionVisitCriteriaBusinessLogic();
                case CacheServiceHelper.ObjectsContants.INSPECTION_VISIT_REQUESTS_LIST:
                case CacheServiceHelper.ObjectsContants.INSPECTION_VISIT_REQUEST_DETAILS:
                    return new UIInspectionVisitRequestBusinessLogic();
                case CacheServiceHelper.ObjectsContants.APPOINTMENT_EDIT:
                    return new UIAppointmentBusinessLogic();
                case CacheServiceHelper.ObjectsContants.APPOINTMENT_REQUESTS_LIST:
                case CacheServiceHelper.ObjectsContants.APPOINTMENT_REQUEST_DETAILS:
                    return new UIAppointmentRequestBusinessLogic();
                case CacheServiceHelper.ObjectsContants.WORKFLOW_INSTANCE_STEP_COMMENT:
                    return new UIWorkflowInstanceStepCommentBusinessLogic();


                case CacheServiceHelper.ObjectsContants.CAREER_PATH:
                    return new UIOrganizationPositionBusinessLogic();
                default: return new UIBusinessLogicBaseClass();
            }
        }
    }
}
