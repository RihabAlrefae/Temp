using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public partial class BusinessTask : BaseEntity
    {
        public BusinessTask() : base() { }
        public int BusinessTaskID { get; set; }
        public string Title { get; set; }

        public string? Description { get; set; }

        public int? OwnerUserAccountID { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? CompletedDate { get; set; }

        public int? TaskPriorityID { get; set; }

        public int? TaskSourceID { get; set; }

        public int? ExternalSourceID { get; set; }



        public override bool IsNew => BusinessTaskID == 0;

        public override int GetIdentity()
        {
            return this.BusinessTaskID;
        }
    }

    public class TaskSummarySearchCriteria
    {
        public int OwnerUserAccountID { get; set; }

        public string TasksSummaryType { get; set; }
    }

    public class TaskListSearchCriteria
    {
        public int OwnerUserAccountID { get; set; }

        public string SearchText { get; set; }

        public bool ShowCompleted { get; set; }
    }

    public struct TasksSummaryType
    {
        public const string LATE = "LATE";
        public const string PENDING = "PENDING";
        public const string IN_QUEUE = "IN_QUEUE";
        public const string COMPLETED = "COMPLETED";

    }

    public struct TaskSearchCriterias
    {
        public const string SERACH_TEXT = "SearchText";
        public const string SHOW_COMPETED = "ShowCompleted";
    }

    public class TaskSummarySearchResult : BaseEntity
    {
        public int Count { get; set; }

        public string GroupingType { get; set; }

        public override int GetIdentity()
        {
            return 0;
        }
    }

    public class TaskListSearchResult : BaseEntity
    {
        public int Count { get; set; }

        public List<BaseEntity> List { get; set; }

        public override int GetIdentity()
        {
            return 0;
        }
    }

    public partial class VW_WORKSPACE_TASKS_LIST : BaseEntity
    {
        public VW_WORKSPACE_TASKS_LIST() : base() { }

        [Key]
        public int BusinessTaskID { get; set; }
        public string TaskTitle { get; set; }

        public string? Description { get; set; }

        public int? TaskPriorityID { get; set; }

        public int? OwnerUserAccountID { get; set; }


        public DateTime DueDate { get; set; }

        public DateTime? CompletedDate { get; set; }
        public override bool IsNew => BusinessTaskID == 0;

        public override int GetIdentity()
        {
            return this.BusinessTaskID;
        }
    }
}
