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
    public class UIBusinessTaskBusinessLogic : UIBusinessLogicBaseClass
    {
        public UIBusinessTaskBusinessLogic()
        {
        }

        public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
        {
            BusinessTask businessTask = baseEntity as BusinessTask;

            businessTask.Title = GetFieldValue(formContent, "divTaskBasicDetails", "txtTaskTitle", "", typeof(string)) as string;

            businessTask.Description = GetFieldValue(formContent, "divTaskBasicDetails", "txtTaskDescription", "", typeof(string)) as string;

            businessTask.TaskPriorityID = GetFieldValue(formContent, "divTaskBasicDetails", "drpPriorities", "", typeof(int?)) as int?;
            businessTask.TaskSourceID = GetFieldValue(formContent, "divTaskBasicDetails", "drpSources", "", typeof(int?)) as int?;
            businessTask.ExternalSourceID = GetFieldValue(formContent, "divTaskBasicDetails", "drpExternalSources", "", typeof(int?)) as int?;

            businessTask.DueDate = (GetFieldValue(formContent, "divTaskBasicDetails", "dtDueDate", "", typeof(DateTime)) as DateTime?).Value;
            businessTask.StartDate = (GetFieldValue(formContent, "divTaskBasicDetails", "dtStartDate", "", typeof(DateTime)) as DateTime?).Value;


            return businessTask;
        }

        public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
        {
            //We have to remove the main actions div, becasue it is managed on the basic section

            formHTML = RemoveControlByAttributeValue(formHTML, "id", "mainFormContrainerActions");

            BusinessTask businessTask = baseEntity as BusinessTask;

            if (businessTask == null || businessTask.GetIdentity() == 0)
            {
                //new task
                formHTML = DisableControlByAttributeValue(formHTML, "id", "drpExternalSources");
                formHTML = RemoveControlByAttributeValue(formHTML, "id", "divTaskExtraFields");
                formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnDeleteTask");
                formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnCompleteTask");
                formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnTurnOnTask");
            }
            else
            {
                using (LookupsBusinessLogic lookupsBusinessLogic = new LookupsBusinessLogic())
                {
                    List<LookupContainer> lookupContainer = lookupsBusinessLogic.GetAllByLookupCode(CacheServiceHelper.CachedConstants.TASKS_SOURCE, operatingUserAccountId);

                    if (businessTask.TaskSourceID != int.Parse(lookupContainer.FirstOrDefault(c => c.Code == CacheServiceHelper.CachedConstants.EXTERNAL).Value))
                    {
                        formHTML = DisableControlByAttributeValue(formHTML, "id", "drpExternalSources");
                    }
                }

                if (businessTask.CompletedDate.HasValue)
                {
                    formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnDeleteTask");
                    formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnCompleteTask");

                    // if the task is complete you cannot edit untel you turn it on 
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "txtTaskTitle");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "txtTaskDescription");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "drpPriorities");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "drpSources");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "drpExternalSources");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "dtStartDate");
                    formHTML = DisableControlByAttributeValue(formHTML, "id", "dtDueDate");

                }
                else
                {
                    formHTML = RemoveControlByAttributeValue(formHTML, "id", "btnTurnOnTask");
                }
            }

            return formHTML;
        }
    }
}
