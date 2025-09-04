using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Appointments;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;
using EmployeeCoPilot.DataAccess.Models.Inspection;
using EmployeeCoPilot.DataAccess.Models.ReportsManagement;
using EmployeeCoPilot.DataAccess.Models.ServiceCatalogue;
using EmployeeCoPilot.DataAccess.Models.SupportingDocuments;
using EmployeeCoPilot.DataAccess.Models.WorkflowManagment;
using Microsoft.EntityFrameworkCore;

namespace EmployeeCoPilot.DataAccess.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<UserAccount> UserAccounts { get; set; }
        public DbSet<BusinessConfiguration> BusinessConfigurations { get; set; }

        public DbSet<BusinessFeature> BusinessFeatures { get; set; }

        public DbSet<BusinessObject> BusinessObjects { get; set; }

        public DbSet<BusinessObjectFeature> BusinessObjectFeatures { get; set; }

        public DbSet<SystemRoleBusinessObjectFeature> SystemRoleBusinessObjectFeatures { get; set; }

        public DbSet<UserInSystemRole> UserInSystemRoles { get; set; }

        public DbSet<SystemRoleCard> SystemRoleCards { get; set; }

        public DbSet<SystemCard> SystemCards { get; set; }

        public DbSet<QueryExecutionTrail> QueryExecutionTrails { get; set; }


        public DbSet<ApplicationForm> ApplicationForms { get; set; }

        public DbSet<GeneralLookup> GeneralLookups { get; set; }

        public DbSet<ApplicationFormComponent> ApplicationFormComponents { get; set; }

        public DbSet<ApplicationFormAction> ApplicationFormActions { get; set; }

        public DbSet<ExceptionLog> ExceptionLogs { get; set; }

        public DbSet<BusinessTask> BusinessTasks { get; set; }

        public DbSet<BusinessRequirement> BusinessRequirements { get; set; }

        public DbSet<VW_BUSINESS_REQUIREMENT_BASIC_DETAILS> VW_BUSINESS_REQUIREMENT_BASIC_DETAILS { get; set; }

        public DbSet<BusinessRequirementReason> BusinessRequirementReasons { get; set; }

        public DbSet<BusinessRequirementDomain> BusinessRequirementDomains { get; set; }

        public DbSet<BusinessRequirementObjective> BusinessRequirementObjectives { get; set; }

        public DbSet<BusinessTaskExtraField> BusinessTaskExtraFields { get; set; }

        public DbSet<VW_WORKSPACE_TASKS_LIST> VW_WORKSPACE_TASKS_LIST { get; set; }

        public DbSet<ServiceCatalogueItem> ServiceCatalogueItems { get; set; }
        public DbSet<VW_SERVICE_CATALOGUE_ITEM> VW_SERVICE_CATALOGUE_ITEM { get; set; }

        public DbSet<ServiceDetail> ServiceDetails { get; set; }

        public DbSet<ServiceRelation> ServiceRelations { get; set; }

        public DbSet<VW_SERVICE_CATALOGUE_ITEMS_LIST> VW_SERVICE_CATALOGUE_ITEMS_LIST { get; set; }

        public DbSet<VW_USER_PROFILE_ROLES> VW_USER_PROFILE_ROLES { get; set; }
        public DbSet<VW_SERVICE_CATALOGUE_REQUEST_TRAIL> VW_SERVICE_CATALOGUE_REQUEST_TRAIL { get; set; }

        public DbSet<WorkflowBusinessType> WorkflowBusinessTypes { get; set; }
        public DbSet<WorkflowDefinition> WorkflowDefinitions { get; set; }
        public DbSet<WorkflowDefinitionBusinessType> WorkflowDefinitionBusinessTypes { get; set; }
        public DbSet<WorkflowDefinitionNextStep> WorkflowDefinitionNextSteps { get; set; }
        public DbSet<WorkflowDefinitionStage> WorkflowDefinitionStages { get; set; }
        public DbSet<WorkflowDefinitionStep> WorkflowDefinitionSteps { get; set; }
        public DbSet<WorkflowInstance> WorkflowInstances { get; set; }
        public DbSet<WorkflowInstanceStep> WorkflowInstanceSteps { get; set; }
        public DbSet<WorkflowStepStatus> WorkflowStepStatuses { get; set; }
        public DbSet<WorkflowStatus> WorkflowStatuses { get; set; }
        public DbSet<WorkflowInstanceDataStoredProcedureResult> AssignedWorkflowInstanceData { get; set; }
        public DbSet<WorkflowInstanceStatusWizardStoredProcedureResult> WorkflowInstanceStatusWizardStoredProcedure { get; set; }
        public DbSet<UserBusinessObjects> UserBusinessObjects { get; set; }
        public DbSet<ServiceComparison> ServiceComparison { get; set; }
        public DbSet<SystemRole> SystemRoles { get; set; }
        public DbSet<BusinessEntityDocument> BusinessEntityDocuments { get; set; }
        public DbSet<VW_BUSINESS_ENTITY_SUPPORTING_DOCUMENTS> VW_BUSINESS_ENTITY_SUPPORTING_DOCUMENTS { get; set; }
        public DbSet<SupportingDocument> SupportingDocuments { get; set; }
        public DbSet<OrganizationCareerPath> OrganizationCareerPaths { get; set; }
        public DbSet<PositionTrainingProgram> PositionTrainingPrograms { get; set; }
        public DbSet<PositionRequiredSkill> PositionRequiredSkills { get; set; }
        public DbSet<PositionLeadershipCompetency> PositionLeadershipCompetencies { get; set; }
        public DbSet<PositionBehavioralCompetency> PositionBehavioralCompetencies { get; set; }
        public DbSet<OrganizationSector> OrganizationSectors { get; set; }
        public DbSet<OrganizationSection> OrganizationSections { get; set; }
        public DbSet<OrganizationPosition> OrganizationPositions { get; set; }
        public DbSet<OrganizationDepartment> OrganizationDepartments { get; set; }
        public DbSet<InspectionVisit> InspectionVisits { get; set; }
        public DbSet<InspectionSiteLookup> InspectionSiteLookups { get; set; }
        public DbSet<InspectionCriteriaConfiguration> InspectionCriteriaConfigurations { get; set; }
        public DbSet<InspectionVisitCriteria> InspectionVisitCriterias { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<VW_APPOINTMENT> VW_APPOINTMENTS { get; set; }

        public DbSet<VW_INSPECTION_VISIT> VW_INSPECTION_VISITS { get; set; }
        public DbSet<NotificationQueue> NotificationQueue { get; set; }
        public DbSet<NotificationTemplate> NotificationTemplates { get; set; }
        public DbSet<WorkflowInstanceStepComment> WorkflowInstanceStepComments { get; set; }
        public DbSet<ReportsDefinition> ReportsDefinitions { get; set; }
        public DbSet<ReportSubscription> ReportSubscriptions { get; set; }
    }
}
