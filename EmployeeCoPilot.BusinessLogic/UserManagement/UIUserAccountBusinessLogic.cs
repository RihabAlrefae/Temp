using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.BusinessLogic.UserManagement
{
    public class UIUserAccountBusinessLogic : UIBusinessLogicBaseClass
    {
        public UIUserAccountBusinessLogic()
        {
        }

        public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            UserAccount userAccount = baseEntity as UserAccount;

            userAccount.Name = GetFieldValue(formContent, "divUserDetails", "txtFullName", "", typeof(string)) as string;

            //userAccount.Email = GetFieldValue(formContent, "administrationDiv", "txtEmail", typeof(string)) as string;

            //userAccount.Mobile = GetFieldValue(formContent, "userProfileDiv", "txtMobile", typeof(string)) as string;

            //userAccount.PassportNumber = GetFieldValue(formContent, "userProfileDiv", "txtPassportNumber", typeof(string)) as string;

            //userAccount.PassportExpiryDate = GetFieldValue(formContent, "userProfileDiv", "txtPassportExpiryDate", typeof(DateTime?)) as DateTime?;

            //userAccount.NationalityID = GetFieldValue(formContent, "userProfileDiv", "drpNationality", typeof(int?)) as int?;

            //userAccount.UserAccountTypeID = int.Parse(GetFieldValue(formContent, "userProfileDiv", "drpUserAccountType", typeof(int)).ToString());

            //userAccount.BusinessEntityTypeID = int.Parse(GetFieldValue(formContent, "userProfileDiv", "drpBusinessEntityType", typeof(int)).ToString());

            return userAccount;
        }

        public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
        {
            UserAccount userAccount = baseEntity as UserAccount;

            if (userAccount != null)
            {
                if (userAccount.IsNew)
                {
                    formHTML = RemoveControlByAttributeValue(formHTML, "data-action", "BLOCK");
                    formHTML = RemoveControlByAttributeValue(formHTML, "data-action", "UNBLOCK");
                }
                else
                {
                    //if (userAccount.IsBlocked)
                    //{
                    //    formHTML = RemoveControlByAttributeValue(formHTML, "data-action", "BLOCK");
                    //}
                    //else if (!userAccount.IsBlocked)
                    //{
                    //    formHTML = RemoveControlByAttributeValue(formHTML, "data-action", "UNBLOCK");
                    //}
                }
            }

            return formHTML;
        }
    }
}
