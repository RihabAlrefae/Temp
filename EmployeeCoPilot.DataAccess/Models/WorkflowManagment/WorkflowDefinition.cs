namespace EmployeeCoPilot.DataAccess.Models.WorkflowManagment
{
    public class WorkflowDefinition : BaseEntity
    {
        public int WorkflowDefinitionID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public bool IsActive { get; set; }

        public override bool IsNew => WorkflowDefinitionID == 0;
        public override int GetIdentity() => WorkflowDefinitionID;
    }
}
