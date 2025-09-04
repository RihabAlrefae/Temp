using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.BusinessLogic.UserManagement
{
    public class UIBusinessRequirementDomainBusinessLogic : UIBusinessLogicBaseClass
    {
        public UIBusinessRequirementDomainBusinessLogic()
        {

        }

        public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            BusinessRequirementDomain businessRequirementDomain = baseEntity as BusinessRequirementDomain;

            businessRequirementDomain.Description = GetFieldValue(formContent, "divBusinessRequirementDomains", "", "Description", typeof(string)) as string;

            businessRequirementDomain.DomainID = (GetFieldValue(formContent, "divBusinessRequirementDomains", "", "DomainID", typeof(int?)) as int?).Value;

            return businessRequirementDomain;
        }

        public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
        {
            return formHTML;
        }
    }
}
