using Microsoft.EntityFrameworkCore;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.BaseClasses;

namespace EmployeeCoPilot.DataAccess.DataAccess.UserManagement
{
    public class BusinessTaskDataAccess : BaseDataAccess
    {
        public BusinessTaskDataAccess(AppDbContext context) : base(context)
        {

        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.BusinessTasks.FirstOrDefault(record => record.BusinessTaskID == id);
        }

        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.BusinessTasks.ToList<BaseEntity>();
        }

        public List<BaseEntity> GetTasksForWorkspace(TaskListSearchCriteria taskListSearchCriteria, int operatingUserAccountId)
        {
            var tasks = Context.VW_WORKSPACE_TASKS_LIST.Where(t => t.OwnerUserAccountID == taskListSearchCriteria.OwnerUserAccountID);


            if (!string.IsNullOrWhiteSpace(taskListSearchCriteria.SearchText))
            {
                taskListSearchCriteria.SearchText = taskListSearchCriteria.SearchText.ToUpper();
                tasks = tasks.Where(t => t.TaskTitle.ToUpper().IndexOf(taskListSearchCriteria.SearchText) > -1);
            }

            if (!taskListSearchCriteria.ShowCompleted)
            {
                tasks = tasks.Where(t => !t.CompletedDate.HasValue);
            }

            return tasks.OrderBy(t => t.DueDate).ToList<BaseEntity>();
        }

        public TaskSummarySearchResult GetTasksSummary(TaskSummarySearchCriteria taskSummarySearchCriteria, int operatingUserAccountId)
        {
            TaskSummarySearchResult taskSummarySearchResult = new TaskSummarySearchResult();

            var tasks = Context.BusinessTasks.Where(t => t.OwnerUserAccountID == taskSummarySearchCriteria.OwnerUserAccountID);

            int count = 0;
            if (taskSummarySearchCriteria.TasksSummaryType == TasksSummaryType.PENDING)
            {
                tasks = tasks.Where(t => !t.CompletedDate.HasValue & t.StartDate.HasValue);
            }
            else if (taskSummarySearchCriteria.TasksSummaryType == TasksSummaryType.IN_QUEUE)
            {
                tasks = tasks.Where(t => !t.CompletedDate.HasValue && !t.StartDate.HasValue);
            }
            else if (taskSummarySearchCriteria.TasksSummaryType == TasksSummaryType.LATE)
            {
                tasks = tasks.Where(t => t.DueDate.Date < DateTime.Now.Date && !t.CompletedDate.HasValue);
            }
            else if (taskSummarySearchCriteria.TasksSummaryType == TasksSummaryType.COMPLETED)
            {
                tasks = tasks.Where(t => t.CompletedDate <= DateTime.Now && t.CompletedDate >= DateTime.Now.AddDays(-30));
            }

            taskSummarySearchResult.Count = tasks.Count();

            return taskSummarySearchResult;
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record

                Context.BusinessTasks.Add(entity as BusinessTask);

                Context.SaveChanges();
            }
            else
            {
                //Update Record

                BusinessTask dbEntity = this.Get(((BusinessTask)entity).BusinessTaskID, operatingUserAccountId) as BusinessTask;//Get the record from DB

                if (dbEntity != null)
                {
                    //Record is found
                    CopyToDBRecord(dbEntity, entity);//Copy the new values to the DB record to be reflected in DB after committing
                }
            }

            return entity;
        }
    }
}
