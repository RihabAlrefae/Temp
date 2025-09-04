using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.LookupManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.BusinessLogic.BusinessRequirementManagement
{
    public class UIBusinessRequirementBusinessLogic : UIBusinessLogicBaseClass
    {
        public UIBusinessRequirementBusinessLogic()
        {
        }

        public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            BusinessRequirement businessRequirement = baseEntity as BusinessRequirement;

            businessRequirement.Title = GetFieldValue(formContent, "divBusinessRequirementBasicDetails", "txtBusinessRequirementTitle", "", typeof(string)) as string;

            businessRequirement.Description = GetFieldValue(formContent, "divBusinessRequirementBasicDetails", "txtBusinessRequirementDescription", "", typeof(string)) as string;

            businessRequirement.BusinessRequirementPriorityID = (GetFieldValue(formContent, "divBusinessRequirementBasicDetails", "drpPriorities", "", typeof(int?)) as int?).Value;

            businessRequirement.RefrenceNumber = DateTime.Now.ToShortDateString();

            businessRequirement.RequestedFromSectorID = (GetFieldValue(formContent, "divBusinessRequirementBasicDetails", "businessRequirementSector", "", typeof(int?)) as int?);

            businessRequirement.RequestedFromDepartmentID = (GetFieldValue(formContent, "divBusinessRequirementBasicDetails", "businessRequirementDepartment", "", typeof(int?)) as int?);

            businessRequirement.RequestedFromSectionID = (GetFieldValue(formContent, "divBusinessRequirementBasicDetails", "businessRequirementSection", "", typeof(int?)) as int?);

            return businessRequirement;
        }

        public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
        {
            //We have to remove the main actions div, becasue it is managed on the basic section

            formHTML = RemoveControlByAttributeValue(formHTML, "id", "mainFormContrainerActions");

            BusinessRequirement businessRequirement = baseEntity as BusinessRequirement;

            if (businessRequirement == null || businessRequirement.GetIdentity() == 0)
            {
                //new task
                formHTML = RemoveControlByAttributeValue(formHTML, "id", "divBusinessRequirementReasons");
                formHTML = RemoveControlByAttributeValue(formHTML, "id", "divBusinessRequirementDomains");
                formHTML = RemoveControlByAttributeValue(formHTML, "id", "divBusinessRequirementObjectives");
            }
            else
            {
                
            }

            return formHTML;
        }
    }
}
