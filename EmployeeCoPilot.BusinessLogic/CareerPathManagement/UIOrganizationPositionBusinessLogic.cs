using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.CareerPathsManagement;

namespace EmployeeCoPilot.BusinessLogic.CareerPathManagement;

public class UIOrganizationPositionBusinessLogic : UIBusinessLogicBaseClass
{
    public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
    {
        var baseEntityList = baseEntity as BaseEntityList;

        if (baseEntityList != null && baseEntityList.List?.Any() == true)
        {
            // Check if the list contains OrganizationPosition entities
            if (baseEntityList.List.First() is OrganizationPosition)
            {
                string targetId = $"OrganizationPosition_{baseEntityList.List.Count}"; // Adjust pattern if needed

                formHTML = RemoveControlByAttributeValue(formHTML, "id", targetId);
            }
        }

        return formHTML;
    }
}
