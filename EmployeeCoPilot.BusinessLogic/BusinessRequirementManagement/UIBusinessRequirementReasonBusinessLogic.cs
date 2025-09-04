using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.BusinessLogic.UserManagement
{
    public class UIBusinessRequirementReasonBusinessLogic : UIBusinessLogicBaseClass
    {
        public UIBusinessRequirementReasonBusinessLogic()
        {
        }

        public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            BusinessRequirementReason businessRequirementReason = baseEntity as BusinessRequirementReason;

            businessRequirementReason.Description = GetFieldValue(formContent, "divBusinessRequirementReasons", "", "Description", typeof(string)) as string;

            businessRequirementReason.ReasonID = (GetFieldValue(formContent, "divBusinessRequirementReasons", "", "ReasonID", typeof(int?)) as int?).Value;

            return businessRequirementReason;
        }

        public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
        {
            return formHTML;
        }
    }
}
