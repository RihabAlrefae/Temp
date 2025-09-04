namespace EmployeeCoPilot.BusinessLogic.BaseClasses
{
    public class CacheServiceHelper
    {
        public struct CachedConstants
        {
            public const string SYSTEM_MODULES = "SYSTEM_MODULES";
            public const string BUSINESS_CONFIGURATIONS = "BUSINESS_CONFIGURATIONS";
            public const string SYS_ADMIN_USER_ACCOUNT_ID = "SYS_ADMIN_USER_ACCOUNT_ID";

            public const string SYS_ADMIN_USER_NAME = "SYSTEM_ADMIN";
            public const string USER_IN_MODULE_LOOKUP = "USER_IN_MODULE_LOOKUP";

            public const string BUSINESS_OBJECTS = "BUSINESS_OBJECTS";

            public const string BUSINESS_FEATURES = "BUSINESS_FEATURES";

            public const string BUSINESS_OBJECT_FEATURES = "BUSINESS_OBJECT_FEATURES";

            public const string SYSTEM_ROLE_BUSINESS_OBJECT_FEATURES = "SYSTEM_ROLE_BUSINESS_OBJECT_FEATURES";

            public const string LABEL_RESOURCES = "LABEL_RESOURCES";
            public const string TASKS_PRIORITY = "TASKS_PRIORITY";
            public const string TASKS_SOURCE = "TASKS_SOURCE";
            public const string EXTERNAL_SOURCE = "EXTERNAL_SOURCE";
            public const string BUSINESS_REQUIREMENT_REASON = "BUSINESS_REQUIREMENT_REASON";
            public const string BUSINESS_REQ_DOMAINS = "BUSINESS_REQ_DOMAINS";
            public const string BUSINESS_REQ_OBJECTIVES = "BUSINESS_REQ_OBJECTIVES";
            public const string SECTORS = "SECTORS";
            public const string DEPARTMENTS = "DEPARTMENTS";
            public const string SECTIONS = "SECTIONS";

            public const string INSPECTION_SITE_TYPE = "INSPECTION_SITE_TYPE";
            public const string INSPECTION_SITE = "INSPECTION_SITE";
            public const string NEW_INSPECTION_SITE = "NEW_INSPECTION_SITE";
            public const string INSPECTION_TYPE = "INSPECTION_TYPE";
            public const string INSPECTION_TYPE_FOR_NEW_SITE = "INSPECTION_TYPE_FOR_NEW_SITE";
            public const string INSPECTION_CRITERIA_CATEGORY = "INSPECTION_CRITERIA_CATEGORY";
            
            
            public const string APPOINTMENT_SERVICES = "APPOINTMENT_SERVICES";
            public const string APPOINTMENT_CUTOMER_TYPES = "APPOINTMENT_CUTOMER_TYPES";
            public const string APPOINTMENT_VISIT_CATEGORY = "APPOINTMENT_VISIT_CATEGORY";
            public const string APPOINTMENT_VISIT_OUTCOMES = "APPOINTMENT_VISIT_OUTCOMES";

            public const string SERVICE_CATALOGUE_STEP_CODES = "SERVICE_CATALOGUE_STEP_CODES";

            public const string EXTERNAL = "EXTERNAL";

            public const string BASE_SERVICES = "BASE_SERVICES";
            public const string BUSINESS_OWNERS = "BUSINESS_OWNERS";
            public const string SERVICE_CLASSIFICATIONS = "SERVICE_CLASSIFICATIONS";
            public const string SERVICE_TYPES = "SERVICE_TYPES";
            public const string SERVICE_PACKAGES = "SERVICE_PACKAGES";
            public const string SERVICE_MODES = "SERVICE_MODES";
            public const string SERVICE_AVGPROCESSINGTIMES = "SERVICE_AVGPROCESSINGTIMES";
            public const string SERVICE_SERVING_TIMES = "SERVICE_SERVING_TIMES";

            public const string SERVICE_RELATIONS = "SERVICE_RELATIONS";
            public const string SERVICE_BENEFICIARIES = "SERVICE_BENEFICIARIES";
            public const string SERVICE_PARTNERS = "SERVICE_PARTNERS";
            public const string SERVICE_FEES = "SERVICE_FEES";
            public const string SERVICE_PAYMONT_METHODS = "SERVICE_PAYMONT_METHODS";
            public const string SERVICE_OUTPUTS = "SERVICE_OUTPUTS";
            public const string SERVICE_REQUIREMENTS_INDIVIDUALS = "SERVICE_REQUIREMENTS_INDIVIDUALS";
            public const string SERVICE_REQUIREMENTS_COMPANIES = "SERVICE_REQUIREMENTS_COMPANIES";
            public const string SERVICE_TEMRMS_CONDITIONS = "SERVICE_TEMRMS_CONDITIONS";
            public const string SERVICE_DELIVIRY_CHANNELS = "SERVICE_DELIVIRY_CHANNELS";
            public const string SERVICE_PROCEDURES = "SERVICE_PROCEDURES";
            public const string SUB_SERVICES = "SUB_SERVICES";
            public const string SUPPORTING_DOCUMENTS = "SUPPORTING_DOCUMENTS";
            public const string BUSINESS_ENTITY_DOCUMENT = "BUSINESS_ENTITY_DOCUMENT";

            public const string WORKFLOW_INSTANCE_STEPS_STATUSES = "WORKFLOW_INSTANCE_STEPS_STATUSES";
            public const string WORKFLOW_INSTANCES_STATUSES = "WORKFLOW_INSTANCES_STATUSES";




        }

        public struct ObjectsContants
        {
            public const string USER_PROFILE = "UserProfile";
            public const string USER_PROFILE_EDIT = "UserProfileEdit";


            public const string MAIN_APPLICATION_MENU = "MainApplicationMenu";

            public const string TOP_NAVIGATION = "TopNavigation";

            public const string LOGIN = "Login";

            public const string SYSTEM_ERROR = "SystemError";
            public const string ACCESS_DENIED = "AccessDenied";
            public const string NOT_FOUND = "NotFound";
            public const string FINANCE_RECONCILIATION = "FinanceReconciliation";

            public const string BUSINESS_TASKS_LIST = "BusinessTasksList";

            public const string BUSINESS_TASK_EDIT = "BusinessTaskEdit";

            public const string BUSINESS_TASK_EXTRA_FIELD = "BusinessTaskExtraField";

            public const string BUSINESS_REQUIREMENT_EDIT = "BusinessRequirementEdit";

            public const string BUSINESS_REQUIREMENT_REASON = "BusinessRequirementReason";
            public const string BUSINESS_REQUIREMENT_DOMAIN = "BusinessRequirementDomain";

            public const string BUSINESS_REQUIREMENT_OBJECTIVE = "BusinessRequirementObjective";

            public const string SERVICE_CATALOGUE_LIST = "ServiceCatalogueList";
            public const string SERVICE_CARD_EDIT = "ServiceCatalogueItemEdit";
            public const string SERVICE_CATALOGUE_ITEM_RELATION = "ServiceRelations";
            public const string SERVICE_CATALOGUE_ITEM_DETAIL = "ServiceCatalogueItemDetail";

            public const string WORKFLOW_STEP_ACTION_FORM = "WORKFLOW_STEP_ACTION_FORM";

            public const string SERVICE_CATALOGUE_REQUEST_LIST = "ServiceCatalogueRequestsList";
            public const string SERVICE_CATALOGUE_REQUEST_DETAILS = "ServiceCatalogueRequestDetails";


            public const string BUSINESS_ENTITY_DOCUMENT = "BUSINESS_ENTITY_DOCUMENT";
            public const string SUPPORTING_DOCUMENTS = "SUPPORTING_DOCUMENTS";
            public const string ORGANIZATION_POSITION = "ORGANIZATION_POSITION";
            public const string POSITION_REQUIRED_SKILL = "POSITION_REQUIRED_SKILL";
            public const string POSITION_TRAINING_PROGRAM = "POSITION_TRAINING_PROGRAM";
            public const string POSITION_LEADERSHIP_COMPETENCY = "POSITION_LEADERSHIP_COMPETENCY";
            public const string POSITION_BEHAVIORAL_COMPETENCY = "POSITION_BEHAVIORAL_COMPETENCY";
            public const string CAREER_PATH = "CareerPaths";


            public const string INSPECTION_VISIT_EDIT = "InspectionVisitEdit";
            public const string INSPECTION_VISITS_LIST = "InspectionVisitsList";
            public const string INSPECTION_VISIT_CRITERIA = "InspectionVisitCriteriaEdit";
            public const string INSPECTION_VISIT_REQUESTS_LIST = "InspectionVisitRequestsList";
            public const string INSPECTION_VISIT_REQUEST_DETAILS = "InspectionVisitRequestDetails";
            
            
            public const string APPOINTMENT_EDIT = "AppointmentEdit";
            public const string APPOINTMENT_LIST = "AppointmentsList";
            public const string APPOINTMENT_REQUEST_DETAILS = "AppointmentRequestDetails";
            public const string APPOINTMENT_REQUESTS_LIST = "AppointmentRequestsList";
            
            public const string REPORTS = "Reports";

            public const string NOTIFICATION_QUEUE = "NotificationQueue";
            public const string WORKFLOW_INSTANCE_STEP_COMMENT = "WorkflowInstanceStepComment";
            public const string REPORT_DEFINITIONS = "ReportDefinitions";
        }

        public struct WorkflowStatusCodes
        {
            public const string Active = "ACTIVE";
            public const string Completed = "COMPLETED";
            public const string Terminated = "TERMINATED";

        }

        public struct WorkflowStepActionCodes
        {
            public const string Submit = "Submit";
            public const string Return = "Return";
            public const string Delegate = "Delegate";
        }
        public struct WorkflowStepStatusCodes
        {
            public const string Draft = "DRAFT";
            public const string Pending = "PENDING";
            public const string Completed = "COMPLETED";
            public const string Terminated = "TERMINATED";
        }
        public struct ServiceCardWorkflowDefinitionStarterCodes
        {
            public const string SERVICE_OWNER = "Service Owner";
            public const string SERVICE_PIONEER = "Service Pioneer";
        }

        public struct ServiceCardWorkflowStepsActionCodes
        {
            public const string Approve = "APPROVE";
            public const string Submit = "SUBMIT";
            public const string RETURN = "RETURN";
            public const string Cancel = "CANCEL";
        }

        public struct BusinesTypeCodes
        {
            public const string SERVICE_CATALOGUE = "SERVICE_CATALOGUE";
            public const string INSPECTION = "INSPECTION";
            public const string SERVICE_APPOINTMENT = "SERVICE_APPOINTMENT";
        }
        public struct WorkflowDefinitionCode
        {
            public const string NEW_INSPECTION_VISIT = "NEW_INSPECTION_VISIT";
            public const string NEW_SERVICE_OWNER = "NEW_SERVICE_OWNER";
            public const string NEW_SERVICE_PIONEER = "NEW_SERVICE_PIONEER";
            public const string MODIFY_SERVICE_OWNER = "MODIFY_SERVICE_OWNER";
            public const string MODIFY_SERVICE_PIONEER = "MODIFY_SERVICE_PIONEER";
            public const string SERVICE_APPOINTMENT_RESERVATION = "SERVICE_APPOINTMENT_RESERVATION";
        }
        public enum ServiceActionType
        {
            AddNew,
            Modify
        }

        public class WorkflowMappingConfig
        {
            public string BusinessType { get; set; }
            public ServiceActionType ActionType { get; set; }
            public string UserRole { get; set; }
            public string WorkflowDefinitionCode { get; set; }
        }

    }
}
