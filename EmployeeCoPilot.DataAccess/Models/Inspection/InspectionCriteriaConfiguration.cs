using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeCoPilot.DataAccess.Models.Inspection;

public class InspectionCriteriaConfiguration : BaseEntity
{
    public InspectionCriteriaConfiguration() : base() { }

    public int InspectionCriteriaConfigurationID { get; set; }

    public string Code { get; set; }
    public string NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public string ComplianceTypeCode { get; set; }
    public int CriteriaOrderInCategory { get; set; }
    public bool AttachementRequired { get; set; }
    public decimal Weight { get; set; }
    public int InspectionCategoryID { get; set; }
    public int Version { get; set; }
    public override bool IsNew => InspectionCriteriaConfigurationID == 0;


    public override int GetIdentity()
    {
        return InspectionCriteriaConfigurationID;
    }
}

