using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.API.RequestDto;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.SupportingDocumentManagement;
using EmployeeCoPilot.DataAccess.Models.SupportingDocuments;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Options;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.API.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class BusinessEntityDocumentController(ApplicationUIManager applicationUIManager,
    CacheService cacheService,
    IOptions<AppSettings> appSettings) : ControllerBase
{
    private readonly CacheService _cacheService = cacheService;
    private readonly AppSettings _appSettings = appSettings.Value;

    private readonly HashSet<string> AllowedFileExtensions = new HashSet<string>
    {
        ".jpg", ".jpeg", ".png", ".gif", ".svg", ".webp", ".bmp", // Image formats
        ".pdf",                          // PDF format
        ".doc", ".docx",                 // Word formats
        ".ppt", ".pptx"                  // PowerPoint formats
    };


    // TODO: After removing Upload Document from Service Catalogue you can revert back the name to Upload Document
    [HttpPost(Name = "UploadBusinessDocument")]
    public IActionResult UploadBusinessDocument(UploadFileDto UploadFileRequest)
    {
        string[] formEncoderFragments = applicationUIManager.DecodeFormEncode(UploadFileRequest.FormEncoder);

        var fileExtension = Path.GetExtension(UploadFileRequest.UploadedFile.FileName);
        if (!AllowedFileExtensions.Contains(fileExtension))
        {
            return BadRequest("File type not allowed.");
        }

        var destinationFolderName = "";
        var basePath = GetBasePath(formEncoderFragments[0], out destinationFolderName);
        var extraPath = Path.Combine(DateTime.Now.ToString("yyyy"), DateTime.Now.ToString("MM"));

        string uploadsFolder = Path.Combine(basePath, destinationFolderName, extraPath);
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        string uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            UploadFileRequest.UploadedFile.CopyTo(fileStream);
        }

        return Ok(new { fileName = Path.Combine(extraPath, uniqueFileName)  });
    }

    [HttpPost(Name = "DeleteDocumentByName")]
    public IActionResult DeleteDocumentByName(DeleteFileByNameDto DeleteFileRequest)
    {

        string[] formEncoderFragments = applicationUIManager.DecodeFormEncode(DeleteFileRequest.FormEncoder);

        var destinationFolderName = "";
        var basePath = GetBasePath(formEncoderFragments[0], out destinationFolderName);
        string fullFilePath = Path.GetFullPath(Path.Combine(basePath, destinationFolderName, DeleteFileRequest.FileName)); // Assumes fullFilePath might just be the filename.

        if (!System.IO.File.Exists(fullFilePath))
        {
            return NotFound($"File not found: {DeleteFileRequest.FileName}");
        }

        try
        {
            System.IO.File.Delete(fullFilePath);
            return Ok(new { success = true });
        }
        catch (IOException ioEx)
        {
            // Handle cases like file being in use, permissions issues, etc.
            return StatusCode(500, $"Failed to delete file due to I/O error: {ioEx.Message}");
        }
        catch (UnauthorizedAccessException uaEx)
        {
            return StatusCode(403, $"Permission denied to delete file: {uaEx.Message}");
        }
        catch (Exception ex)
        {
            // Catch any other unexpected errors
            return StatusCode(500, $"An unexpected error occurred while deleting the file: {ex.Message}");
        }
    }

    [HttpPost(Name = "DownloadDocumentByName")]
    public IActionResult DownloadDocumentByName(DownloadViewFileByNameDto DownloadFileRequest)
    {
        string[] formEncoderFragments = applicationUIManager.DecodeFormEncode(DownloadFileRequest.FormEncoder);

        var destinationFolderName = "";
        var basePath = GetBasePath(formEncoderFragments[0], out destinationFolderName);
        string fullFilePath = Path.GetFullPath(Path.Combine(basePath, destinationFolderName, DownloadFileRequest.FileName)); // Assumes fullFilePath might just be the filename.


        if (!System.IO.File.Exists(fullFilePath))
        {
            return NotFound("File not found");
        }

        //Get file content
        byte[] fileBytes = System.IO.File.ReadAllBytes(fullFilePath);
   
        //Return file
        var provider = new FileExtensionContentTypeProvider();
        string contentType;
        if (!provider.TryGetContentType(DownloadFileRequest.FileName, out contentType))
        {
            contentType = "application/octet-stream";
        }
        return File(fileBytes, contentType, DownloadFileRequest.FileName);
    }

    [HttpGet(Name = "DownloadBusinessDocument")]
    public IActionResult DownloadBusinessDocument(string documentId)
    {

        // Get the document entity
        using (var businessEntityLogic = new BusinessEntityDocumentBusinessLogic())
        {
            BusinessEntityDocument document = businessEntityLogic.Get(int.Parse(documentId), -1) as BusinessEntityDocument;

            if (document == null || string.IsNullOrEmpty(document.DocumentPath))
            {
                return NotFound("Document not found");
            }

            // Get file path

            var destinationFolderName = "";
            var basePath = GetBasePath(ObjectsContants.SERVICE_CATALOGUE_REQUEST_DETAILS, out destinationFolderName);

            string filePath = Path.Combine(basePath, destinationFolderName, document.DocumentPath);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("File not found");
            }

            // Get file content
            byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
            string fileName = Path.GetFileName(document.DocumentPath);

            // Return file
            var provider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
            string contentType;
            if (!provider.TryGetContentType(fileName, out contentType))
            {
                contentType = "application/octet-stream";
            }

            // ✅ Return the file with proper MIME and file name
            return File(fileBytes, contentType, fileName);
        }
}

    [HttpPost(Name = "ViewDocumentByName")]
    public IActionResult ViewDocumentByName(DownloadViewFileByNameDto ViewFileRequest)
    {
        string[] formEncoderFragments = applicationUIManager.DecodeFormEncode(ViewFileRequest.FormEncoder);

        var destinationFolderName = "";
        var basePath = GetBasePath(formEncoderFragments[0], out destinationFolderName);

        string normalizedFilePath = Path.GetFullPath(Path.Combine(basePath, destinationFolderName, ViewFileRequest.FileName)); // Assumes fullFilePath might just be the filename.


        if (!System.IO.File.Exists(normalizedFilePath))
        {
            return NotFound("File not found");
        }

        //Get file content
        byte[] fileBytes = System.IO.File.ReadAllBytes(normalizedFilePath);

        string base64Image = "data:image/" + Path.GetExtension(normalizedFilePath) + ";base64," + Convert.ToBase64String(fileBytes);

        return Ok(new { fileBase64 = base64Image });

    }

    private string GetBasePath(string formCode, out string moduleFolderName)
    {
        switch (formCode)
        {
            case ObjectsContants.INSPECTION_VISIT_REQUEST_DETAILS:
                moduleFolderName = _appSettings.FileConfiguration.InspectionFolderName;
                break;
            case ObjectsContants.SERVICE_CATALOGUE_REQUEST_DETAILS:
                moduleFolderName = _appSettings.FileConfiguration.ServiceCatalogueItemFolderName;
                break;
            default:
                moduleFolderName = "";
                break;
        }

        return _appSettings.FileConfiguration.BasePath;
    }
}

