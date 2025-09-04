using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.LookupManagement;
using EmployeeCoPilot.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.BusinessLogic.UserManagement
{
    public class UIExceptionLogBusinessLogic : UIBusinessLogicBaseClass
    {
        public UIExceptionLogBusinessLogic()
        {
        }

        public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            ExceptionLog exceptionLog = baseEntity as ExceptionLog;


            return exceptionLog;
        }

       
    }
}
