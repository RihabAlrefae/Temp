namespace EmployeeCoPilot.DataAccess.Models.WorkflowManagment
{
    public class WorkflowBusinessType : BaseEntity
    {
        public int WorkflowBusinessTypeID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public bool IsActive { get; set; }

        public override bool IsNew => WorkflowBusinessTypeID == 0;
        public override int GetIdentity() => WorkflowBusinessTypeID;
    }
}
