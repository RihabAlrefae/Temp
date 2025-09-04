using EmployeeCoPilot.BusinessLogic.AppointmentManagement;
using EmployeeCoPilot.BusinessLogic.BusinessConfigurationManagement;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.CareerPathManagement;
using EmployeeCoPilot.BusinessLogic.InspectionVisitManagement;
using EmployeeCoPilot.BusinessLogic.NotificationManagement;
using EmployeeCoPilot.BusinessLogic.ServiceCatalogueManagement;
using EmployeeCoPilot.BusinessLogic.ServiceCatalogueRequestsManagement;
using EmployeeCoPilot.BusinessLogic.SupportingDocumentManagement;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.BusinessLogic.BaseClasses
{
    public class BusinessEntitiesFactoryEngine
    {
        public BusinessEntitiesFactoryEngine() { }

        public IBusinessEntityFactory GetBusinessEntityFactory(string entityCode, AppDbContext? dbContext, List<BusinessValidationResult>? businessValidationResults, CacheService cacheService = null)
        {
            switch (entityCode)
            {

                case CacheServiceHelper.ObjectsContants.MAIN_APPLICATION_MENU:
                case CacheServiceHelper.ObjectsContants.TOP_NAVIGATION:
                case CacheServiceHelper.ObjectsContants.LOGIN:
                
                    if (dbContext != null)
                        return new MainApplicationMenuBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new MainApplicationMenuBusinessLogic();
                case CacheServiceHelper.ObjectsContants.SYSTEM_ERROR:
                case CacheServiceHelper.ObjectsContants.ACCESS_DENIED:
                case CacheServiceHelper.ObjectsContants.NOT_FOUND:
                case CacheServiceHelper.ObjectsContants.FINANCE_RECONCILIATION:
                    if (dbContext != null)
                        return new ExceptionLogBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new ExceptionLogBusinessLogic();
                case CacheServiceHelper.ObjectsContants.BUSINESS_TASKS_LIST:
                case CacheServiceHelper.ObjectsContants.BUSINESS_TASK_EDIT:
                    if (dbContext != null)
                        return new BusinessTaskBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new BusinessTaskBusinessLogic();
                case CacheServiceHelper.ObjectsContants.BUSINESS_TASK_EXTRA_FIELD:
                    if (dbContext != null)
                        return new BusinessTaskExtraFieldBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new BusinessTaskExtraFieldBusinessLogic();
                case CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_EDIT:
                    if (dbContext != null)
                        return new BusinessRequirementBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new BusinessRequirementBusinessLogic();
                case CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_REASON:
                    if (dbContext != null)
                        return new BusinessRequirementReasonBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new BusinessRequirementReasonBusinessLogic();
                case CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_DOMAIN:
                    if (dbContext != null)
                        return new BusinessRequirementDomainBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new BusinessRequirementDomainBusinessLogic();
                case CacheServiceHelper.ObjectsContants.BUSINESS_REQUIREMENT_OBJECTIVE:
                    if (dbContext != null)
                        return new BusinessRequirementObjectiveBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new BusinessRequirementObjectiveBusinessLogic();
                case CacheServiceHelper.ObjectsContants.SERVICE_CATALOGUE_LIST:
                case CacheServiceHelper.ObjectsContants.SERVICE_CARD_EDIT:
                    if (dbContext != null)
                        return new ServiceCatalogueItemBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new ServiceCatalogueItemBusinessLogic();
                case CacheServiceHelper.ObjectsContants.SERVICE_CATALOGUE_ITEM_RELATION:
                    if (dbContext != null)
                        return new ServiceRelationBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new ServiceRelationBusinessLogic();
                
                case CacheServiceHelper.ObjectsContants.SERVICE_CATALOGUE_REQUEST_LIST:
                case CacheServiceHelper.ObjectsContants.SERVICE_CATALOGUE_REQUEST_DETAILS:
                    if (dbContext != null)
                        return new ServiceCatalogueRequestBusinessLogic(dbContext, businessValidationResults, cacheService);
                    else
                        return new ServiceCatalogueRequestBusinessLogic(cacheService);
                case CacheServiceHelper.ObjectsContants.SERVICE_CATALOGUE_ITEM_DETAIL:
                    if (dbContext != null)
                        return new ServiceDetailBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new ServiceDetailBusinessLogic();
                case CacheServiceHelper.ObjectsContants.USER_PROFILE_EDIT:
                    if (dbContext != null)
                        return new UserAccountBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new UserAccountBusinessLogic();

                case CacheServiceHelper.ObjectsContants.BUSINESS_ENTITY_DOCUMENT:
                    if (dbContext != null)
                        return new BusinessEntityDocumentBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new BusinessEntityDocumentBusinessLogic();
                    

                case CacheServiceHelper.ObjectsContants.SUPPORTING_DOCUMENTS:
                    if (dbContext != null)
                        return new SupportingDocumentBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new SupportingDocumentBusinessLogic();    

                case CacheServiceHelper.ObjectsContants.ORGANIZATION_POSITION:
                    if (dbContext != null)
                        return new OrganizationPositionBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new OrganizationPositionBusinessLogic();   

                case CacheServiceHelper.ObjectsContants.CAREER_PATH:
                    if (dbContext != null)
                        return new OrganizationSectorBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new OrganizationSectorBusinessLogic();

                case CacheServiceHelper.ObjectsContants.POSITION_REQUIRED_SKILL:
                    if (dbContext != null)
                        return new PositionRequiredSkillBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new PositionRequiredSkillBusinessLogic(); 

                case CacheServiceHelper.ObjectsContants.POSITION_TRAINING_PROGRAM:
                    if (dbContext != null)
                        return new PositionTrainingProgramBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new PositionTrainingProgramBusinessLogic();
                         
                case CacheServiceHelper.ObjectsContants.POSITION_LEADERSHIP_COMPETENCY:
                    if (dbContext != null)
                        return new PositionLeadershipCompetencyBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new PositionLeadershipCompetencyBusinessLogic();
                         
                case CacheServiceHelper.ObjectsContants.POSITION_BEHAVIORAL_COMPETENCY:
                    if (dbContext != null)
                        return new PositionBehavioralCompetencyBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new PositionBehavioralCompetencyBusinessLogic();
                
                case CacheServiceHelper.ObjectsContants.INSPECTION_VISIT_EDIT:
                case CacheServiceHelper.ObjectsContants.INSPECTION_VISITS_LIST:
                    if (dbContext != null)
                        return new InspectionVisitBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new InspectionVisitBusinessLogic();

                case CacheServiceHelper.ObjectsContants.INSPECTION_VISIT_REQUESTS_LIST:
                case CacheServiceHelper.ObjectsContants.INSPECTION_VISIT_REQUEST_DETAILS:
                    if (dbContext != null)
                        return new InspectionVisitRequestBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new InspectionVisitRequestBusinessLogic();

                case CacheServiceHelper.ObjectsContants.APPOINTMENT_EDIT:
                case CacheServiceHelper.ObjectsContants.APPOINTMENT_LIST:
                    if (dbContext != null)
                        return new AppointmentBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new AppointmentBusinessLogic();

                case CacheServiceHelper.ObjectsContants.APPOINTMENT_REQUEST_DETAILS:
                case CacheServiceHelper.ObjectsContants.APPOINTMENT_REQUESTS_LIST:
                    if (dbContext != null)
                        return new AppointmentRequestBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new AppointmentRequestBusinessLogic();
                    
                case CacheServiceHelper.ObjectsContants.WORKFLOW_INSTANCE_STEP_COMMENT:
                    if (dbContext != null)
                        return new WorkflowInstanceStepCommentBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new WorkflowInstanceStepCommentBusinessLogic();

                case CacheServiceHelper.ObjectsContants.NOTIFICATION_QUEUE:
                    if (dbContext != null)
                        return new NotificationQueueBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new NotificationQueueBusinessLogic();

                case CacheServiceHelper.ObjectsContants.REPORTS:
                    if (dbContext != null)
                        return new ReportsBusinessLogic(dbContext, businessValidationResults);
                    else
                        return new ReportsBusinessLogic();


                default: return null;
            }
        }
    }
}
