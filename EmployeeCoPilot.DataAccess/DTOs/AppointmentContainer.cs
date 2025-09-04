using EmployeeCoPilot.DataAccess.DTO;
using EmployeeCoPilot.DataAccess.Models;

namespace EmployeeCoPilot.DataAccess.DTOs;

public class AppointmentRequestedServiceConfiguration
{
    public int ServiceID { get; set; }
    public string ServiceCode { get; set; }
    public string ServiceName { get; set; }
    public int WeeksToDisplay { get; set; }
    public double VisitPeriod { get; set; }
    public double VisitsTimeSpan { get; set; }
    public int RequestReceiverUserAccountID { get; set; }
    public int[]? RequestDelegationToUserAccountIDs { get; set; }
    public List<TimingRequestedServiceConfiguration> AcceptedTiming { get; set; }   
}
public class TimingRequestedServiceConfiguration
{
    public string Day { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }

}
public class AvailableDayDto : BaseEntity
{
    public int AvailableDayDtoID { get; set; }
    public string DayOfWeekName { get; set; } // e.g., "Monday"
    public DateOnly Date { get; set; } // Specific date (e.g., 2025-07-28)
    public string Text { get; set; }
    public override int GetIdentity()
    {
        return AvailableDayDtoID;
    }

}
public class AvailableSlotDto : BaseEntity
{
    public int AvailableSlotDtoID { get; set; }
    public TimeSpan TimeFrom { get; set; } // Start time of the slot
    public TimeSpan TimeTo { get; set; } // End time of the slot
    public string Value { get; set; }
    public string Text { get; set; }

    public override int GetIdentity()
    {
        return AvailableSlotDtoID;
    }
}

public class AppointmentsAdvanceSearchCriteria : WorkflowsInstanceListSearchCriteria
{
    public int? RequestedServiceID { get; set; }
    public int? CustomerTypeID { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerEmail { get; set; }
    public DateOnly? RequestedDateFrom { get; set; }
    public DateOnly? RequestedDateTo { get; set; }
    public int? VisitCategoryID { get; set; }
    public string? VisitReason { get; set; }
    public int? VisitOutcomeID { get; set; }
    public string? VisitNotes { get; set; }
    public DateTime? CompletedDateFrom { get; set; }
    public DateTime? CompletedDateTo { get; set; }
    public int? PageIndex { get; set; }
    public int? PageSize { get; set; }
}


public struct AppointmentUserType
{
    public const string MAIN_SERVICE_REQUEST_RECEIVER = "MAIN_SERVICE_REQUEST_RECEIVER";
    public const string SERVICE_REQUEST_DELEGATER = "SERVICE_REQUEST_DELEGATER";
}

public struct AppointmentServiceStepCodes
{
    public const string APPOINTMENT_REQUEST_REVIEW = "APPOINTMENT_REQUEST_REVIEW";
    public const string APPOINTMENT_REQUEST_DELEGATION = "APPOINTMENT_REQUEST_DELEGATION";
    public const string APPOINTMENT_VISIT_COMPLETION = "APPOINTMENT_VISIT_COMPLETION";
}

public struct AppointmentSearchCriteriasForDropDown
{

    public const string REQUESTED_SERVICE_ID = "RequestedServiceID";
    public const string CUSTOMER_TYPE_ID = "CustomerTypeID";
    public const string CUSTOMER_NAME = "CustomerName";
    public const string CUSTOMER_EMAIL = "CustomerEmail";
    public const string REQUESTED_DATE_FROM = "RequestedDateFrom";
    public const string REQUESTED_DATE_TO = "RequestedDateTo";
    public const string VISIT_CATEGORY_ID = "VisitCategoryID";
    public const string VISIT_REASON = "VisitReason";
    public const string VISIT_OUTCOME_ID = "VisitOutcomeID";
    public const string VISIT_NOTES = "VisitNotes";
    public const string COMPLETED_DATE_FROM = "CompletedDateFrom";
    public const string COMPLETED_DATE_TO = "CompletedDateTo";
    public const string SEARCH_TEXT = "SearchText";

    public const string REQUESTED_DATE = "RequestedDate";
}

