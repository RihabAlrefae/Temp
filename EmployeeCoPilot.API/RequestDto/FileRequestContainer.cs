namespace EmployeeCoPilot.API.RequestDto;

public class UploadFileDto
{
    public IFormFile UploadedFile { get; set; }
    public string FormEncoder { get; set; }
}

public class DeleteFileByNameDto
{
    public string? FileName { get; set; }
    public string? FormEncoder { get; set; }
}

public class DownloadViewFileByNameDto
{
    public string? FileName { get; set; }
    public string? FormEncoder { get; set; }
}

