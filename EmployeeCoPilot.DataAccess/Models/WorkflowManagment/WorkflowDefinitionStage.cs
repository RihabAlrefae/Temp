namespace EmployeeCoPilot.DataAccess.Models.WorkflowManagment
{
    public class WorkflowDefinitionStage : BaseEntity
    {
        public int WorkflowDefinitionStageID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int WorkflowDefinitionID { get; set; }
        public bool IsActive { get; set; }
        public string? FormIcon { get; set; }
        public int SortOrder { get; set; }
        public override bool IsNew => WorkflowDefinitionStageID == 0;
        public override int GetIdentity() => WorkflowDefinitionStageID;
    }
}
