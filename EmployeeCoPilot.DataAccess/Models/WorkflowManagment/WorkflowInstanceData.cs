using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeCoPilot.DataAccess.Models.WorkflowManagment;

public class WorkflowInstanceDataStoredProcedureResult : BaseEntity
{
    [Key]
    public int WorkflowInstanceID { get; set; }
    public int WorkflowInstanceStepID { get; set; }
    public string BusinessTypeName { get; set; }
    public int BusinessEntityID { get; set; }
    public string StepName { get; set; }
    public string StepCode { get; set; }
    public string SenderName { get; set; }
    public DateTime? StartDate { get; set; }
    public override int GetIdentity() => WorkflowInstanceID;

}



// Result for View 
public class WorkflowInstanceRequestData : WorkflowInstanceDataStoredProcedureResult
{
    public  string BusinessRecordArabicDescription { get; set; }
    public  string? BusinessRecordEnglishDescription { get; set; }
}


public class WorkflowInstanceStatusWizardStoredProcedureResult : BaseEntity
{
    [Key]
    public int WorkflowDefinitionStageID { get; set; }
    public string StageName { get; set; }
    public string StageIcon{ get; set; }
    public int IsCurrent { get; set; }
    public string? StageStepStatusCode { get; set; }
    public int? StageStepOwnerAccountID { get; set; }
    public DateTime? StageStepStartDate { get; set; }
   
    [NotMapped]
    public string? StageStatusIcon { get; set; }
    [NotMapped]
    public string? StageStatusText { get; set; }

    [NotMapped]
    public string? LastStep { get; set; }
    [NotMapped]
    public string? ActiveCssClass { get; set; }
    public override int GetIdentity() => WorkflowDefinitionStageID;
}

