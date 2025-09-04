using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.BusinessLogic.UserManagement
{
    public class UIBusinessRequirementObjectiveBusinessLogic : UIBusinessLogicBaseClass
    {
        public UIBusinessRequirementObjectiveBusinessLogic()
        {

        }

        public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            BusinessRequirementObjective businessRequirementObjective = baseEntity as BusinessRequirementObjective;

            businessRequirementObjective.Description = GetFieldValue(formContent, "divBusinessRequirementObjectives", "", "Description", typeof(string)) as string;

            businessRequirementObjective.ObjectiveID = (GetFieldValue(formContent, "divBusinessRequirementObjectives", "", "ObjectiveID", typeof(int?)) as int?).Value;

            return businessRequirementObjective;
        }

        public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
        {
            return formHTML;
        }
    }
}
