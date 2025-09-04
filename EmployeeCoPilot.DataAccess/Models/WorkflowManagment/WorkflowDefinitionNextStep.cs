namespace EmployeeCoPilot.DataAccess.Models.WorkflowManagment
{
    public class WorkflowDefinitionNextStep : BaseEntity
    {
        public int WorkflowDefinitionNextStepID { get; set; }
        public int WorkflowDefintionFromStepID { get; set; }
        public int WorkflowDefintionToStepID { get; set; }
        public string? BusinessAction { get; set; }
        public bool IsActive { get; set; }

        public override bool IsNew => WorkflowDefinitionNextStepID == 0;
        public override int GetIdentity() => WorkflowDefinitionNextStepID;
    }
}
