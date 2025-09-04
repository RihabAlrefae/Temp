using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeCoPilot.DataAccess.Models.SupportingDocuments;

public class BusinessEntityDocument : BaseEntity
{
    public int BusinessEntityDocumentID { get; set; }
    public int? BusinessEntityID { get; set; }
    public string? BusinessTypeCode { get; set; }
    public int? SupportingDocumentID { get; set; }
    public string? DocumentPath { get; set; }
    public bool IsActive { get; set; } = true;
    public override bool IsNew => BusinessEntityDocumentID == 0;

    public override int GetIdentity() => BusinessEntityDocumentID;
}
public class VW_BUSINESS_ENTITY_SUPPORTING_DOCUMENTS : BaseEntity
{
    public VW_BUSINESS_ENTITY_SUPPORTING_DOCUMENTS() : base() { }
    [Key]
    public int BusinessEntityDocumentID { get; set; }
    public int? BusinessEntityID { get; set; }
    public int? SupportingDocumentID { get; set; }
    public string? BusinessTypeCode { get; set; }
    public string? ArabicDocumentName { get; set; }
    public string? EnglishDocumentName { get; set; }
    public string? DocumentPath { get; set; }
    public bool IsActive { get; set; }
    public override bool IsNew => BusinessEntityDocumentID == 0;

    public override int GetIdentity() => BusinessEntityDocumentID;
}
