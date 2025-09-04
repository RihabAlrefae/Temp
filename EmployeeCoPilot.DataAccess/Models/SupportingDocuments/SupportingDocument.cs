namespace EmployeeCoPilot.DataAccess.Models.SupportingDocuments
{
    public class SupportingDocument : BaseEntity
    {
        public int SupportingDocumentID { get; set; }
        public int DocumentTypeID { get; set; }
        public bool IsRequired { get; set; }
        public int WorkflowDefinitionBusinessTypeID { get; set; }
        public int? MaxSize { get; set; }
        public string? AcceptedFileTypes { get; set; }
        public bool IsActive { get; set; }

        public override bool IsNew => SupportingDocumentID == 0;

        public override int GetIdentity() => SupportingDocumentID;
    }
}
