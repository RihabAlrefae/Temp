using EmployeeCoPilot.DataAccess.Models;
using System.ComponentModel.DataAnnotations;

namespace EmployeeCoPilot.DataAccess.DTO
{
    public class StartWorkflowContainer
    {
        public string DefinitionCode { get; set; }
        public int BusinessEntityId { get; set; }
        public int? StepOwnerUserAccountID {  get; set; }
        public string? Comment { get; set; }
        public string? AttachmentPath { get; set; }
    }
    public class MoveForwardWorkflowContainer
    {
        public int InstanceId { get; set; }
        public int CurrentStepId { get; set; }
        public string ActionCode { get; set; }
        public string? Comment { get; set; }
        public string? AttachmentPath { get; set; } 
        public int? OwnerUserAccountID { get; set; } 
        public bool InheritOwnerFromWorkflowOnLastStep { get; set; }    

    }
    public class NotificationContainer
    {
        public List<string> Emailto { get; set; }
        public string Subject { get; set; }
        public string BodyHTML { get; set; }

    }
    
    public class WorkflowsInstanceListSearchCriteria
    {
        public string RequestScope { get; set; }
        public string RequestStatus { get; set; }
        public string BusinessTypeCode { get; set; }
        public string[]? WorkflowDefinitionCodes { get; set; }
        public string[]? StepCodes { get; set; }
        public int? InstanceId { get; set; }
        public DateTime? InstanceCreateFromDate { get; set; }
        public DateTime? InstanceCreateToDate { get; set; }
        public int? SentFromAccountID { get; set; }
        public DateTime? SendFromDate { get; set; }
        public DateTime? SendToDate { get; set; }
        public int? OwnerUserAccountID { get; set; }
        public int CurrentLoggedInUserID { get; set; }
        public string? SearchText { get; set; }
    }

    public class WorkflowRequestsResult : BaseEntity
    {
        [Key]
        public int WorkflowInstanceID { get; set; }
        public DateTime? WorkflowInstanceCompletedData { get; set; }
        public int BusinessEntityID { get; set; }
        public string BusinessTypeCode { get; set; }
        public string BusinessTypeNameArabic { get; set; }
        public string BusinessTypeNameEnglish { get; set; }
        public string WorkflowDefinitionCode { get; set; }
        public string WorkflowDefinitionNameArabic { get; set; }
        public string WorkflowDefinitionNameEnglish { get; set; }
        public string WorkflowStepCode { get; set; }
        public string WorkflowStepNameArabic { get; set; }
        public string WorkflowStepNameEnglish { get; set; }
        public int WorkflowInstanceStepID { get; set; }    
        public DateTime? WorkflowStepStartedDate { get; set; }
        public DateTime? WorkflowStepCompletedDate { get; set; }
        public DateTime WorkflowStepCreatedDate { get; set; }
        public int WorkflowStepStatusID { get; set; }
        public string WorkflowStepStatusCode { get; set; }
        public string WorkflowStepStatusNameArabic { get; set; }
        public string WorkflowStepStatusNameEnglish { get; set; }
        public int WorkflowStepCreatorUserAccountID { get; set; }
        public string WorkflowStepCreatorUserNameArabic { get; set; }
        public string WorkflowStepCreatorUserNameEnglish { get; set; }
        public int WorkflowStepOwnerUserAccountID { get; set; }
        public string WorkflowStepOwnerUserNameArabic { get; set; }
        public string WorkflowStepOwnerUserNameEnglish { get; set; }
        public override int GetIdentity() => WorkflowInstanceID;
    }


    public struct WorkFlowStepActions
    {
        public const string NEW_STEP = "NEW_STEP";
        public const string START_STEP = "START_STEP";
        public const string NEW_STEP_WITH_START = "NEW_STEP_WITH_START";
        public const string NEW_STEP_WITH_PICK = "NEW_STEP_WITH_PICK";
        public const string PICK_STEP = "PICK_STEP";
        public const string CANCEL_STEP = "CANCEL_STEP";
    }

    public struct WorkflowInstanceSearchCriterias
    {
        public const string INSTANCE_ID = "InstanceId";
        public const string INSTANCE_CREATE_FROM_DATE = "InstanceCreateFromDate";
        public const string INSTANCE_CREATE_TO_DATE = "InstanceCreateToDate";
        public const string SENT_FROM = "SentFrom";
        public const string SEND_FROM_DATE = "SendFromDate";
        public const string SEND_TO_DATE = "SendToDate";
        public const string INSTANCE_STATUS = "InstanceStepStatus";
        public const string SERACH_TEXT = "SearchText";
    }


    public struct WorkflowInstanceRequestScope
    {
        public const string ALL_REQUESTS = "ALL_REQUESTS";
        public const string USER_REQUESTS = "USER_REQUESTS";
    }

    public struct WorkflowInstanceRequestStatus
    {
        public const string IN_PROGRESS = "IN_PROGRESS";
        public const string PENDING = "PENDING";
        public const string QUEUED = "QUEUED";
        public const string COMPLETED = "COMPLETED";
        public const string TERMINATED = "TERMINATED";
    }







}
