using EmployeeCoPilot.DataAccess.DTO;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeCoPilot.DataAccess.Models.WorkflowManagment
{
    public class WorkflowInstanceStep : BaseEntity
    {
        public int WorkflowInstanceStepID { get; set; }
        public int WorkflowDefinitionStepID { get; set; }
        public int WorkflowInstanceID { get; set; }
        public int WorkflowStepStatusID { get; set; }
        public int? OwnerUserAccountID { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public DateTime? TerminatedDate { get; set; }
        public string? StepComment { get; set; }
        public string? AttachmentFilePath { get; set; }
        public override bool IsNew => WorkflowInstanceStepID == 0;
        public override int GetIdentity() => WorkflowInstanceStepID;

        // For Post 
        [NotMapped]
        public string? OperationType { get; set; }

        // For Get
        [NotMapped]
        public string StepCode { get; set; }
        [NotMapped]
        public string StepNameArabic { get; set; }
        [NotMapped]
        public string StepNameEnglish { get; set; }
        [NotMapped]
        public string StepStatusCode { get; set; }
        [NotMapped]
        public string WorkflowStatusCode { get; set; }

        [NotMapped]
        public List<WorkflowInstanceStepComment> StepComments { get; set; }

        [NotMapped]
        public NotificationContainer notificationContainer { get; set; }

    }

    public class VW_SERVICE_CATALOGUE_REQUEST_TRAIL : BaseEntity
    {
        [Key]
        public int WorkflowInstanceStepID { get; set; }
        public int WorkflowInstanceID { get; set; }
        public string StepName { get; set; }
        public string? AssignedTo { get; set; }
        public string? StartDate { get; set; }
        public string? StepComment { get; set; }
        public string? AttachmentFilePath { get; set; }

        [NotMapped]
        public List<BaseEntity> StepComments { get; set; } 

        public override int GetIdentity() => WorkflowInstanceStepID;
    }
}
