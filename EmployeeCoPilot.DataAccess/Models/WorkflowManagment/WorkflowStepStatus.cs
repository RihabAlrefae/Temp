namespace EmployeeCoPilot.DataAccess.Models.WorkflowManagment
{
    public class WorkflowStepStatus : BaseEntity
    {
        public WorkflowStepStatus() : base() { }

        public int WorkflowStepStatusID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public bool IsActive { get; set; }
        public int CreatedByUserAccountID { get; set; }
        public DateTime CreationDate { get; set; }
        public int ModifiedByUserAccountID { get; set; }
        public DateTime ModificationDate { get; set; }

        public override bool IsNew => WorkflowStepStatusID == 0;
        public override int GetIdentity() => WorkflowStepStatusID;
    }
}
