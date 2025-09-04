using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeCoPilot.DataAccess.Models.Inspection;

public class InspectionVisit : BaseEntity
{
    public InspectionVisit() : base() { }
    public int InspectionVisitID { get; set; }
    public int InspectionSiteTypeID { get; set; }
    public int InspectionSiteID { get; set; }
    public int InspectionTypeID { get; set; }
    public bool? IsFollowup { get; set; } = false;
    public int? FollowedUpVisitID { get; set; }
    public int InspectorUserAccountID { get; set; }
    public DateOnly ScheduledDate { get; set; }
    public TimeOnly ScheduledTimeStart { get; set; }
    public TimeOnly ScheduledTimeEnd { get; set; }
    public DateTime? CompletedDate { get; set; }
    public decimal? FinalResultPercentage { get; set; }
    public string? Notes { get; set; }
    public override bool IsNew => InspectionVisitID == 0;

    [NotMapped]
    public int WorkflowInstanceID { get; set; }


    public override int GetIdentity()
    {
        return InspectionVisitID;
    }
}


public class VW_INSPECTION_VISIT : BaseEntity
{
    [Key]
    public int InspectionVisitID { get; set; }
    public int InspectionSiteTypeID { get; set; }
    public string ArabicInspectionSiteTypeName { get; set; }
    public string? EnglishInspectionSiteTypeName { get; set; }
    public int InspectionSiteID { get; set; }
    public string ArabicInspectionSiteName { get; set; }
    public string? EnglishInspectionSiteName { get; set; }
    public int InspectionTypeID { get; set; }
    public string ArabicInspectionTypeName { get; set; }
    public string? EnglishInspectionTypeName { get; set; }
    public int InspectorUserAccountID { get; set; }
    public string ArabicInspectorName { get; set; } 
    public string? EnglishInspectorName { get; set; }
    public DateOnly ScheduledDate { get; set; }
    public TimeOnly ScheduledTimeStart { get; set; }
    public TimeOnly ScheduledTimeEnd { get; set; }
    public DateTime? CompletedDate { get; set; }
    public decimal? FinalResultPercentage { get; set; }
    public string? Notes { get; set; }
    public bool? IsFollowup { get; set; } = false;

    public int? FollowedUpVisitID { get; set; }
    public string ArabicUserCreatorName { get; set; }
    public string? EnglishUserCreatorName { get; set; }
    public string ArabicUserModifierName { get; set; }
    public string? EnglishUserModifierName { get; set; }
    [NotMapped]
    public string LastStepCode { get; set; }

    [NotMapped]
    public double ConfiguredVisitPeriod { get; set; }

    public override int GetIdentity()
    {
        return InspectionVisitID;
    }
}