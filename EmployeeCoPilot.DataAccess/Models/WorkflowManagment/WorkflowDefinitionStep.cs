namespace EmployeeCoPilot.DataAccess.Models.WorkflowManagment
{
    public class WorkflowDefinitionStep : BaseEntity
    {
        public int WorkflowDefinitionStepID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public bool IsStart { get; set; }
        public bool IsEnd { get; set; }
        public bool IsActive { get; set; }
        public int WorkflowDefinitionID { get; set; }
        public int WorkflowDefinitionStageID { get; set; }
        public int CreatedByUserAccountID { get; set; }
        public DateTime CreationDate { get; set; }
        public int ModifiedByUserAccountID { get; set; }
        public DateTime ModificationDate { get; set; }

        public override bool IsNew => WorkflowDefinitionStepID == 0;
        public override int GetIdentity() => WorkflowDefinitionStepID;
    }
}
