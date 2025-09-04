using EmployeeCoPilot.DataAccess.DTO;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeCoPilot.DataAccess.Models.Appointments;

public class Appointment : BaseEntity, IAppointmentDetails
{
    public int AppointmentID { get; set; }
    public int RequestedServiceID { get; set; }
    public int CustomerTypeID { get; set; }
    public string CustomerName { get; set; }
    public string CustomerEmail { get; set; }
    public DateOnly RequestedDate { get; set; }
    public TimeOnly RequestedTime { get; set; }
    public int VisitCategoryID { get; set; }
    public string VisitReason { get; set; } 
    public int? VisitOutcomeID { get; set; }
    public string? VisitNotes { get; set; }
    public DateTime? CompletedDate { get; set; }
    public override bool IsNew => AppointmentID == 0;

    [NotMapped]
    public int WorkflowInstanceID { get; set; }

    [NotMapped]
    public string LastStepCode { get; set; }


    [NotMapped]
    public string UserType { get; set; }

    public override int GetIdentity()
    {
        return AppointmentID;
    }
}


public class VW_APPOINTMENT : BaseEntity, IAppointmentDetails, IAppointmentLookupDetails
{
    [Key]
    public int AppointmentID { get ; set ; }
    public int RequestedServiceID { get ; set ; }
    public int CustomerTypeID { get ; set ; }
    public string CustomerName { get ; set ; }
    public string CustomerEmail { get ; set ; }
    public DateOnly RequestedDate { get ; set ; }
    public TimeOnly RequestedTime { get ; set ; }
    public int VisitCategoryID { get ; set ; }
    public string VisitReason { get ; set ; }
    public int? VisitOutcomeID { get ; set ; }
    public string? VisitNotes { get ; set ; }
    public DateTime? CompletedDate { get ; set ; }
    public override bool IsNew => AppointmentID == 0;

    public string ArabicRequestedServiceName { get; set; }
    public string EnglishRequestedService { get; set; }
    public string ArabicCustomerType { get; set; }
    public string EnglishCustomerType { get; set; }
    public string ArabicVisitCategory { get; set; }
    public string EnglishVisitCategory { get; set; }
    public string? ArabicVisitOutcome { get; set; }
    public string? EnglishVisitOutcome { get; set; }

    [NotMapped]
    public int WorkflowInstanceID { get; set; }

    [NotMapped]
    public string LastStepCode { get; set; }

    [NotMapped]
    public string UserType { get; set; }

    public override int GetIdentity()
    {
        return AppointmentID;
    }
}

public class AppointmentRequestsResult : WorkflowRequestsResult,
                                         IAppointmentDetails,
                                         IAppointmentLookupDetails
{
    public int AppointmentID { get; set; }
    public int RequestedServiceID { get; set; }
    public string ArabicRequestedServiceName { get; set; }
    public string? EnglishRequestedService { get; set; }
    public int CustomerTypeID { get; set; }
    public string ArabicCustomerType { get; set; }
    public string? EnglishCustomerType { get; set; }
    public string CustomerName { get; set; }
    public string CustomerEmail { get; set; }
    public DateOnly RequestedDate { get; set; }
    public TimeOnly RequestedTime { get; set; }
    public string ArabicVisitCategory { get; set; }
    public string? EnglishVisitCategory { get; set; }
    public int VisitCategoryID { get; set; }
    public string VisitReason { get; set; }
    public string? ArabicVisitOutcome { get; set; }
    public string? EnglishVisitOutcome { get; set; }
    public int? VisitOutcomeID { get; set; }
    public string? VisitNotes { get; set; }
    public DateTime? CompletedDate { get; set; }

}



public interface IAppointmentDetails
{
    int AppointmentID { get; set; }
    int RequestedServiceID { get; set; }
    int CustomerTypeID { get; set; }
    string CustomerName { get; set; }
    string CustomerEmail { get; set; }
    DateOnly RequestedDate { get; set; }
    TimeOnly RequestedTime { get; set; }
    int VisitCategoryID { get; set; }
    string VisitReason { get; set; }
    int? VisitOutcomeID { get; set; }
    string? VisitNotes { get; set; }
    DateTime? CompletedDate { get; set; }

}



public interface IAppointmentLookupDetails
{
     string ArabicRequestedServiceName { get; set; }
     string EnglishRequestedService { get; set; }
     string ArabicCustomerType { get; set; }
     string EnglishCustomerType { get; set; }
     string ArabicVisitCategory { get; set; }
     string EnglishVisitCategory { get; set; }
     string? ArabicVisitOutcome { get; set; }
     string? EnglishVisitOutcome { get; set; }
}