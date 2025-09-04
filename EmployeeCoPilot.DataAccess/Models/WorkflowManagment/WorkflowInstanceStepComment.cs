namespace EmployeeCoPilot.DataAccess.Models.WorkflowManagment
{
    public class WorkflowInstanceStepComment : BaseEntity
    {
        public int WorkflowInstanceStepCommentID { get; set; }
        public string? WorkflowInstanceStepCommentText { get; set; }
        public int WorkflowInstanceStepID { get; set; }
        public bool IsDone { get; set; }
        public override bool IsNew => WorkflowInstanceStepCommentID == 0;
        public override int GetIdentity()
        {
            return WorkflowInstanceStepCommentID;
        }
    }
}
