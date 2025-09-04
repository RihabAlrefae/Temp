namespace EmployeeCoPilot.API.Models;


public class DocumentUploadModel
{
    public IFormFile File { get; set; }
    public int? SupportingDocumentID { get; set; }
    public int? BusinessEntityID { get; set; }

}
