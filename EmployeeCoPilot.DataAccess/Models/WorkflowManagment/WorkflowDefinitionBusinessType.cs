namespace EmployeeCoPilot.DataAccess.Models.WorkflowManagment
{
    public class WorkflowDefinitionBusinessType : BaseEntity
    {
        public int WorkflowDefinitionBusinessTypeID { get; set; }
        public int WorkflowDefinitionID { get; set; }
        public int WorkflowBusinessTypeID { get; set; }
        public bool IsActive { get; set; }
        public string? StarterCode { get; set; }

        public override bool IsNew => WorkflowDefinitionBusinessTypeID == 0;
        public override int GetIdentity() => WorkflowDefinitionBusinessTypeID;
    }

    public struct WorkflowDefinitionBusinessTypeConstant
    {
        public const string SERVICE_OWNER_WORKFLOW = "SERVICE_OWNER_WORKFLOW";
        public const string SERVICE_PIONEER_WORKFLOW = "SERVICE_PIONEER_WORKFLOW";

    }

}
