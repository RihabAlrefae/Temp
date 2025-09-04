using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Appointments;

namespace EmployeeCoPilot.BusinessLogic.AppointmentManagement;

public class UIAppointmentBusinessLogic : UIBusinessLogicBaseClass
{
    public override string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
    {
        formHTML = RemoveControlByAttributeValue(formHTML, "id", "mainFormContrainerActions");
        return formHTML;
    }

    public override BaseEntity ConvertToModel(BaseEntity baseEntity, FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        Appointment appointment = (baseEntity as Appointment)!;

        if (formContent.ComponentContents!.FirstOrDefault(d => d.ComponentUnqiueId == "divAppointmentDetails") != null)
        {
            appointment.CustomerTypeID = (GetFieldValue(formContent, "divAppointmentDetails", "drpCustomerTypes", "", typeof(int?)) as int?)!.Value;
            appointment.CustomerName = (GetFieldValue(formContent, "divAppointmentDetails", "txtCustomerName", "", typeof(string)) as string)!;
            appointment.CustomerEmail = (GetFieldValue(formContent, "divAppointmentDetails", "txtCustomerEmail", "", typeof(string)) as string)!;
            appointment.RequestedServiceID = (GetFieldValue(formContent, "divAppointmentDetails", "drpAppointmentServices", "", typeof(int?)) as int?)!.Value;
            appointment.VisitCategoryID = (GetFieldValue(formContent, "divAppointmentDetails", "drpVisitCategory", "", typeof(int?)) as int?)!.Value;
            appointment.RequestedDate = (GetFieldValue(formContent, "divAppointmentDetails", "dtRequestedDate", "", typeof(DateOnly?)) as DateOnly?)!.Value;
            appointment.RequestedTime = (GetFieldValue(formContent, "divAppointmentDetails", "dtRequestedTime", "", typeof(TimeOnly?)) as TimeOnly?)!.Value;
            appointment.VisitReason = (GetFieldValue(formContent, "divAppointmentDetails", "txtVisitReason", "", typeof(string)) as string)!;
        }

        else if (formContent.ComponentContents!.FirstOrDefault(d => d.ComponentUnqiueId == "divAppointmentOutCome") != null)
        {
            appointment.VisitOutcomeID = (GetFieldValue(formContent, "divAppointmentOutCome", "drpVisitOutcomes", "", typeof(int?)) as int?)!.Value;
            appointment.VisitNotes = (GetFieldValue(formContent, "divAppointmentOutCome", "txtVisitNotes", "", typeof(string)) as string)!;
        }
        return appointment;
    }
}
