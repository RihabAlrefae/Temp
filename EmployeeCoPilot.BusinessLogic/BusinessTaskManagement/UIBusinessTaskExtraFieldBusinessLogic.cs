using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.BusinessLogic.UserManagement
{
    public class UIBusinessTaskExtraFieldBusinessLogic : UIBusinessLogicBaseClass
    {
        public UIBusinessTaskExtraFieldBusinessLogic()
        {
        }

        public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            BusinessTaskExtraField businessTaskExtraField = baseEntity as BusinessTaskExtraField;

            businessTaskExtraField.FieldValue = GetFieldValue(formContent, "divTaskExtraFields", "", "FieldValue", typeof(string)) as string;

            businessTaskExtraField.FieldTitle = GetFieldValue(formContent, "divTaskExtraFields", "", "FieldTitle", typeof(string)) as string;

            return businessTaskExtraField;
        }

        public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
        {
            //UserAccount userAccount = baseEntity as UserAccount;

            //if (userAccount != null)
            //{
            //    if (userAccount.IsNew)
            //    {
            //        formHTML = RemoveControlByAttributeValue(formHTML, "data-action", "BLOCK");
            //        formHTML = RemoveControlByAttributeValue(formHTML, "data-action", "UNBLOCK");
            //    }
            //    else
            //    {
            //        //if (userAccount.IsBlocked)
            //        //{
            //        //    formHTML = RemoveControlByAttributeValue(formHTML, "data-action", "BLOCK");
            //        //}
            //        //else if (!userAccount.IsBlocked)
            //        //{
            //        //    formHTML = RemoveControlByAttributeValue(formHTML, "data-action", "UNBLOCK");
            //        //}
            //    }
            //}

            return formHTML;
        }
    }
}
