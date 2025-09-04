namespace EmployeeCoPilot.DataAccess.Models.WorkflowManagment
{
    public class WorkflowStatus : BaseEntity
    {
        public WorkflowStatus() : base() { }

        public int WorkflowStatusID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public bool IsActive { get; set; }
        public int CreatedByUserAccountID { get; set; }
        public DateTime CreationDate { get; set; }
        public int ModifiedByUserAccountID { get; set; }
        public DateTime ModificationDate { get; set; }

        public override bool IsNew => WorkflowStatusID == 0;
        public override int GetIdentity() => WorkflowStatusID;
    }
}
