using EmployeeCoPilot.DataAccess.DTO;

namespace EmployeeCoPilot.DataAccess.DTOs;


public class ServiceCatalogueRequestsAdvanceSearchCriteria : WorkflowsInstanceListSearchCriteria
{
    public string? ServiceArabicName { get; set; }
    public int? BaseServiceID { get; set; }
    public string? ServiceCode { get; set; }
    public int? BusinessOwnerID { get; set; }
    public string? SearchText { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 10;
}

public class  ServiceCatalogueRequestsResult : WorkflowRequestsResult
{
    public int ServiceCatalogueItemID { get; set; }
    public string ServiceCode { get; set; }
    public string ServiceNameArabic { get; set; }
    public string? ServiceNameEnglish { get; set; }
    public string ArabicBaseServiceName { get; set; }
    public string? ArabicPackageName { get; set; }
    public string ArabicBusinessOwnerName { get; set; }
    public DateOnly ActivationDate { get; set; }

}
public struct ServiceCataloueRequestSearchCriterias
{
    public const string SERVICE_ARABIC_NAME = "ServiceArabicName";
    public const string BASE_SERVICE_ID = "BaseServiceID";
    public const string SERVICE_CODE = "ServiceCode";
    public const string BUSINESS_OWNER_ID = "BusinessOwnerID";
    public const string STEP_CODE = "StepCodes";
    public const string SERACH_TEXT = "SearchText";
}

