namespace EmployeeCoPilot.API.Models
{
    public class ExcelsheetUploaderContainer
    {
        public DateTime UploadDate { get; set; } // User-selected date
        public List<IFormFile> Files { get; set; } // Multiple Excel files

    }
}
