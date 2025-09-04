using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.DataAccess.DataAccess.NotificationManagement
{
    public class NotificationTemplateDataAccess : BaseDataAccess
    {
        public NotificationTemplateDataAccess(AppDbContext context) : base(context)
        {

        }

        public override BaseEntity? Get(int id, int operatingUserAccountId)
        {
            return Context.NotificationTemplates.FirstOrDefault(e => e.NotificationTemplateID == id);
        }
        public override List<BaseEntity> GetAll(int operatingUserAccountId)
        {
            return Context.NotificationTemplates.ToList<BaseEntity>();
        }

        public BaseEntity? GetByStepID(int stepId, int operatingUserAccountId)
        {
            return Context.NotificationTemplates.FirstOrDefault(e => e.WorkflowDefinitionStepID == stepId);
        }
    }
}
