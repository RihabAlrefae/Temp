using EmployeeCoPilot.DataAccess.DTO;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EmployeeCoPilot.DataAccess.DTOs;


public class InspectionBusinessConfiguration
{
    public double VisitPeriod { get; set; }
    public double VisitsTimeSpan { get; set; }
    public int[] InspectorManager { get; set; }
    public List<SiteTypeInspectorConfiguration> SiteTypeInspectorConfigurations { get; set; }
    public List<InspectionTimingConfiguration> InspectionTimingConfiguration { get; set; }
}

public class SiteTypeInspectorConfiguration
{
    public int InspectionSiteTypeID { get; set; }
    public required int[] InspectorUserAccountIDs { get; set; }
}

public class InspectionTimingConfiguration
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public DayOfWeek Day { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }

}

public class InspectionVisitRequestsAdvanceSearchCriteria : WorkflowsInstanceListSearchCriteria
{
    public List<int> InspectionSiteTypeID { get; set; } = [];
    public int? InspectionSiteID { get; set; }
    public int? InspectionTypeID { get; set; }
    public int? InspectorUserAccountID { get; set; }
    public DateTime? ScheduledDateFrom { get; set; }
    public DateTime? ScheduledDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 10;
}

public class InspectionVisitRequestsResult : WorkflowRequestsResult
{
    public int InspectionVisitID { get; set; }
    public string ArabicInspectionSiteTypeName { get; set; }
    public string? EnglishInspectionSiteTypeName { get; set; }
    public string ArabicInspectionSiteName { get; set; }
    public string? EnglishInspectionSiteName { get; set; }
    public string ArabicInspectionTypeName { get; set; }
    public string? EnglishInspectionTypeName { get; set; }
    public string ArabicInspectorName { get; set; }
    public string? EnglishInspectorName { get; set; }
    public DateOnly ScheduledDate { get; set; }
    public TimeOnly ScheduledTimeStart { get; set; }
    public TimeOnly ScheduledTimeEnd { get; set; }
    public DateTime? CompletedDate { get; set; }
    public decimal? FinalResultPercentage { get; set; }
    public string? Notes { get; set; }

}

public class InspectionVisitCriteriaAssessmentResult : BaseEntity
{
    public int InspectionVisitID { get; set; }
    public decimal TotalAssessmentValue { get; set; }
    public string TotalAssessmentPercentage { get; set; }

    public List<InspectionVisitCriteriaCategoryDto> Categories { get; set; }

    public override int GetIdentity()
    {
        return InspectionVisitID;
    }
}

public class InspectionVisitCriteriaCategoryDto : BaseEntity
{
    [Key]
    public int InspectionCriteriaCategoryID { get; set; }
    public string NameArabic { get; set; }
    public string NameEnglish { get; set; }
    public decimal CategoryAssessmentValue { get; set; }
    public decimal LastCategoryAssessmentValue { get; set; }
    public string LastCategoryAssessmentPercentage { get; set; }
    public string CategoryAssessmentPercentage { get; set; }

    public List<InspectionVisitCriteriaDto> InspectionCategoryCriterias { get; set; }

    public override int GetIdentity()
    {
        return InspectionCriteriaCategoryID;
    }
}
public class InspectionVisitCriteriaCategoryForPDFDto : BaseEntity
{
    [Key]
    public int InspectionCriteriaCategoryID { get; set; }
    public string NameArabic { get; set; }
    public string NameEnglish { get; set; }
    public string CategoryAssessmentPercentage { get; set; }
    public List<InspectionVisitCriteriaForPDFDto> InspectionCategoryCriterias { get; set; }

    public override int GetIdentity()
    {
        return InspectionCriteriaCategoryID;
    }
}



public class InspectionVisitCriteriaDto : BaseEntity
{
    public int InspectionVisitCriteriaID { get; set; }
    public string NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public string ComplianceTypeCode { get; set; }
    public string? Note { get; set; }
    public List<InspectionVisitCriteriaAttachmentDto>? Attachments { get; set; }
    public string? AttachmentFileNames { get; set; }
    public int InspectionCategoryID { get; set; }
    public decimal CriteriaWeightWithinCategory { get; set; }
    public decimal CriteriaWeightWithinTotal { get; set; }
    public int? CriteriaValue { get; set; }
    public decimal CriteriaAssessmentValue { get; set; }
    public string CriteriaAssessmentPercentage { get; set; }
    public decimal? LastCriteriaAssessmentValue { get; set; }
    public string? LastCriteriaAssessmentPercentage { get; set; }
    public string CriteriaConfiguredWeight { get; set; }

    [NotMapped]
    public bool? IsFollowupVisit{ get; set; }

    [NotMapped]
    public string CategoryAssessmentPercentage { get; set; }
    public override int GetIdentity()
    {
        return InspectionVisitCriteriaID;
    }
}
public class InspectionVisitCriteriaForPDFDto : BaseEntity
{
    public int InspectionVisitCriteriaID { get; set; }
    public string NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? Note { get; set; }
    public string CriteriaAssessmentPercentage { get; set; }
    public string CriteriaConfiguredWeight { get; set; }
    public override int GetIdentity()
    {
        return InspectionVisitCriteriaID;
    }
}

public class InspectionVisitCriteriaAttachmentDto : BaseEntity
{
    public int BusinessEntityDocumentID { get; set; }
    public string? AttachmentFileName { get; set; }
    public string? IdAttachmentFileName { get; set; }
    public override int GetIdentity()
    {
        return BusinessEntityDocumentID;
    }
}


public class CompletedInspectionVisitPDFReportDTO : VW_INSPECTION_VISIT
{
    public List<InspectionVisitCriteriaCategoryForPDFDto> CategoryAssesments { get; set; }    
}

public struct InspectionVisitStepCodes
{
    public const string VISIT_SCHEDULED = "VISIT_SCHEDULED";
    public const string SITE_VISIT = "SITE_VISIT";
}

public struct InspectionVisitSearchCriterias
{
    public const string INSPECTION_SITE_TYPE_ID = "InspectionSiteTypeID";
    public const string INSPECTION_SITE_ID = "InspectionSiteID";
    public const string INSPECTION_TYPE_ID = "InspectionTypeID";
    public const string INSPECTOR_USER_ACCOUNT_ID = "InspectorUserAccountID";
    public const string SEARCH_TEXT = "SearchText";
    public const string SCHEDULED_DATE_FROM = "SCHEDULED_DATE_FROM";
    public const string SCHEDULED_DATE_TO = "SCHEDULED_DATE_TO";
}
public struct InspectionVisitSearchCriteriasForDropDown
{
    public const string SERACH_TEXT = "SearchText";
    public const string NEW_SITE_CHECKED = "NewSiteChecked";
    public const string INSPECTION_SITE_TYPE_ID = "InspectionSiteTypeID";
}

public struct InspectionUserType
{
    public const string MANAGER = "Manager";
    public const string INSPECTOR = "Inspector";
}