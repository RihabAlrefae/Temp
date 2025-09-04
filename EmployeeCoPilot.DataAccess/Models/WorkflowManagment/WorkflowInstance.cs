using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeCoPilot.DataAccess.Models.WorkflowManagment
{
    public class WorkflowInstance : BaseEntity
    {
        [Key]
        public int WorkflowInstanceID { get; set; }
        public DateTime? CompletedDate { get; set; } 
        public int WorkflowDefinitionBusinessTypeID { get; set; }
        public int BusinessEntityID { get; set; }
        public int WorkflowStatusID { get; set; }

        public override bool IsNew => WorkflowInstanceID == 0;
        public override int GetIdentity() => WorkflowInstanceID;

        [NotMapped]
        public string StatusCode { get; set; }
    }


}
