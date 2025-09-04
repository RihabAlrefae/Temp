
namespace EmployeeCoPilot.DataAccess.Models.Inspection;

public class InspectionSiteLookup : BaseEntity
{
    public int InspectionSiteLookupID { get; set; }

    public string Code { get; set; }
    public string NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? Location { get; set; }
    public string? Phone { get; set; }
    public string? Fax { get; set; }
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? ManagerName { get; set; }
    public string? ProvidedServices { get; set; }
    public string? LookupCode { get; set; }
    public int InspectionSiteTypeID { get; set; }
    public bool IsSiteCertified { get; set; }
    public bool IsActive { get; set; }


    public override int GetIdentity()
    {
        return InspectionSiteLookupID;
    }
}
