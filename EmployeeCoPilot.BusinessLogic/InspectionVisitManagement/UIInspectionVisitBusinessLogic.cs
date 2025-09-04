using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;


namespace EmployeeCoPilot.BusinessLogic.InspectionVisitManagement;

public class UIInspectionVisitBusinessLogic : UIBusinessLogicBaseClass
{
    public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        InspectionVisit inspectionVisit = baseEntity as InspectionVisit;

        if (CheckControlContentExistInFormContent(formContent, "inspectionSiteType"))
        {
            inspectionVisit.InspectionSiteTypeID = (GetFieldValue(formContent, "divInspectionVisitDetails", "inspectionSiteType", "", typeof(int?)) as int?).Value;
        }

        if (CheckControlContentExistInFormContent(formContent, "inspectionSite"))
        {
            inspectionVisit.InspectionSiteID = (GetFieldValue(formContent, "divInspectionVisitDetails", "inspectionSite", "", typeof(int?)) as int?).Value;
        }

        if (CheckControlContentExistInFormContent(formContent, "inspectionType"))
        {
            inspectionVisit.InspectionTypeID = (GetFieldValue(formContent, "divInspectionVisitDetails", "inspectionType", "", typeof(int?)) as int?).Value;
        }

        if (CheckControlContentExistInFormContent(formContent, "inspector"))
        {
            inspectionVisit.InspectorUserAccountID = (GetFieldValue(formContent, "divInspectionVisitDetails", "inspector", "", typeof(int?)) as int?).Value;

        }

        if (CheckControlContentExistInFormContent(formContent, "dtScheduledDate"))
        {
            inspectionVisit.ScheduledDate = (GetFieldValue(formContent, "divInspectionVisitDetails", "dtScheduledDate", "", typeof(DateOnly?)) as DateOnly?).Value;
        }

        if (CheckControlContentExistInFormContent(formContent, "dtScheduledTimeStart"))
        {
            inspectionVisit.ScheduledTimeStart = (GetFieldValue(formContent, "divInspectionVisitDetails", "dtScheduledTimeStart", "", typeof(TimeOnly?)) as TimeOnly?).Value;
        }

        if (CheckControlContentExistInFormContent(formContent, "dtScheduledTimeEnd"))
        {
            inspectionVisit.ScheduledTimeEnd = (GetFieldValue(formContent, "divInspectionVisitDetails", "dtScheduledTimeEnd", "", typeof(TimeOnly?)) as TimeOnly?).Value;
        }
        if (CheckControlContentExistInFormContent(formContent, "txtNotes"))
        {
            inspectionVisit.Notes = GetFieldValue(formContent, "divInspectionVisitDetails", "txtNotes", "", typeof(string)) as string;
        }
        if (CheckControlContentExistInFormContent(formContent, "visitType"))
        {
            inspectionVisit.IsFollowup = (bool?)GetFieldValue(formContent, "divInspectionVisitDetails", "visitType", "", typeof(bool)) ?? false;
        }


        return inspectionVisit;
    }

    public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
    {
        formHTML = RemoveControlByAttributeValue(formHTML, "id", "mainFormContrainerActions");

        return formHTML;
    }

    private bool CheckControlContentExistInFormContent(FormContent formContent, string fieldName)
    {
       var controlContent =  formContent.ComponentContents!.First().ControlContents.FirstOrDefault(cc => cc.ControlId == fieldName);
        if (controlContent == null)
            return false;
        return true;

    }
}
