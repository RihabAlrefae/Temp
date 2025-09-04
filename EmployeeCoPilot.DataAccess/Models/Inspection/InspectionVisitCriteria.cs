using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeCoPilot.DataAccess.Models.Inspection;

public class InspectionVisitCriteria : BaseEntity
{
    public InspectionVisitCriteria() : base() { }

    public int InspectionVisitCriteriaID { get; set; }

    public int InspectionVisitID { get; set; }

    public int InspectionCriteriaConfigurationID { get; set; }

    public int? Value { get; set; } // Nullable int for NULLable column
    public int? LastVisitValue { get; set; } // Nullable int for NULLable column

    public string? Notes { get; set; }


    public override bool IsNew => InspectionVisitCriteriaID == 0;

    [NotMapped]
    public int SupportingDocumentLookupId { get; set; }
    
    [NotMapped]
    public List<string>? AttachmentFiles { get; set; }

    public override int GetIdentity()
    {
        return InspectionVisitCriteriaID;
    }
}