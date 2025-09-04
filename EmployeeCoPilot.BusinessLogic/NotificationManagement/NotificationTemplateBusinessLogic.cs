using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.NotificationManagement;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.BusinessLogic.NotificationManagement
{
    public class NotificationTemplateBusinessLogic : BaseBusinessLogic
    {
        public NotificationTemplateBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults)
        : base(context, businessValidationResults)
        {
        }

        public BaseEntity? GetByStepId(int stepId, int operatingUserAccountId)
        {
            NotificationTemplateDataAccess notificationTemplateDataAccess = new NotificationTemplateDataAccess(Context);
            return notificationTemplateDataAccess.GetByStepID(stepId, operatingUserAccountId);
        }
    }
}
