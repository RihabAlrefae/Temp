using ClosedXML.Excel;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

namespace EmployeeCoPilot.API.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class FinanceReconController(UIContent uIContent,
    ApplicationUIManager applicationUIManager,
    IOptions<AppSettings> appSettings,
    IWebHostEnvironment env,
    CacheService cacheService) : ControllerBase
{
    private readonly UIContent _uIContent = uIContent;
    private readonly ApplicationUIManager _applicationUIManager = applicationUIManager;
    private readonly AppSettings _appSettings = appSettings.Value;
    private readonly IWebHostEnvironment _env = env;
    private readonly CacheService _cacheService = cacheService;


    [HttpPost("UploadExcel")]
    public IActionResult UploadExcel(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file uploaded.");
        }

        var chequeDetails = new List<FinanceReconChequeDetail>();

        try
        {
            using (var stream = new MemoryStream())
            {
                file.CopyTo(stream);
                using (var workbook = new XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheet(1); // First sheet
                    var rows = worksheet.RangeUsed().RowsUsed(); // Get used rows

                    foreach (var row in rows.Skip(1)) // Skip header row
                    {
                        chequeDetails.Add(new FinanceReconChequeDetail
                        {
                            DraweeBank = row.Cell(1).GetString(),
                            DueDate = DateTime.ParseExact(row.Cell(2).GetString(), "dd-MM-yyyy", CultureInfo.InvariantCulture),
                            ChequeNumber = row.Cell(3).GetString(),
                            Amount = row.Cell(4).GetValue<decimal>()
                        });
                    }
                }
            }

            return Ok(chequeDetails); // Return list of objects as JSON
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Error processing file: " + ex.Message);
        }
    }

    [HttpPost("UploadMultipleExcels")]
    public IActionResult UploadMultipleExcels([FromForm] ExcelsheetUploaderContainer request)
    {
        if (request.Files == null || request.Files.Count == 0)
        {
            return BadRequest("No files uploaded.");
        }

        var allChequeDetails = new List<FinanceReconChequeDetail>();

        try
        {
            foreach (var file in request.Files)
            {
                using (var stream = new MemoryStream())
                {
                    file.CopyTo(stream);
                    using (var workbook = new XLWorkbook(stream))
                    {
                        var worksheet = workbook.Worksheet(1); // First sheet
                        var rows = worksheet.RangeUsed().RowsUsed(); // Get used rows

                        foreach (var row in rows.Skip(1)) // Skip header row
                        {
                            allChequeDetails.Add(new FinanceReconChequeDetail
                            {
                                DraweeBank = row.Cell(1).GetString(),
                                DueDate = DateTime.ParseExact(row.Cell(2).GetString(), "dd-MM-yyyy", CultureInfo.InvariantCulture),
                                ChequeNumber = row.Cell(3).GetString(),
                                Amount = row.Cell(4).GetValue<decimal>()
                            });
                        }
                    }
                }
            }


            //ApplicationUIManager applicationUIManager = new ApplicationUIManager(_appSettings, _env, _httpContextAccessor, _cacheService);
            //BusinessFeature businessFeature = new BusinessFeature();
            //BaseEntityList baseEntityList = new BaseEntityList();

            //baseEntityList.List = allChequeDetails;

            //_uIContent.HTML = applicationUIManager.PopulateHTMLData(applicationUIManager.LoadHTML("\\FinanceReconciliation\\TABURevenueRTReadingResult.html"), CacheServiceHelper.ObjectsContants.FINANCE_RECONCILIATION, baseEntityList);

            return Ok(_uIContent);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Error processing files: " + ex.Message);
        }
    }


    [HttpPost("UploadTABURevenueRT")]
    public IActionResult UploadTABURevenueRT([FromForm] ExcelsheetUploaderContainer request)
    {
        if (request.Files == null || request.Files.Count == 0)
        {
            _uIContent.HTML = _applicationUIManager.GetLabelValue("FinanceRecon", "NO_FILE_UPLOADED");
        }

        ExcelSheetValidationResult excelSheetValidationResult = new ExcelSheetValidationResult();

        excelSheetValidationResult = ValidateTabuRevenueSheet(request, _applicationUIManager);

        if (!excelSheetValidationResult.IsValid)
        {
            _uIContent.HTML = excelSheetValidationResult.ValidationResultHTML;
        }
        else
        {
            var allChequeDetails = new List<TABURevenueRTCheques>();

            try
            {
                foreach (var file in request.Files)
                {
                    using (var stream = new MemoryStream())
                    {
                        file.CopyTo(stream);
                        using (var workbook = new XLWorkbook(stream))
                        {
                            var worksheet = workbook.Worksheet(1); // First sheet
                            var rows = worksheet.RangeUsed().RowsUsed(); // Get used rows

                            foreach (var row in rows.Skip(1)) // Skip header row
                            {
                                allChequeDetails.Add(new TABURevenueRTCheques
                                {
                                    ReceiptNumber = row.Cell(1).GetString() + " / " + row.Cell(2).GetString(),
                                    ProcedureNumber = row.Cell(4).GetString() + " / " + row.Cell(5).GetString(),
                                    ProcedureType = row.Cell(6).GetString(),
                                    ReceiptDate = DateTime.ParseExact(row.Cell(7).GetString().Substring(0, 10), "dd/MM/yyyy", CultureInfo.InvariantCulture),
                                    ReceiptAmount = row.Cell(8).GetValue<decimal>(),
                                    RTOffice = row.Cell(9).GetString(),
                                    BeneName = row.Cell(10).GetString(),
                                    PaymentMethod = row.Cell(14).GetString(),
                                    ChequeNumber = row.Cell(15).GetString(),
                                    ChequeDate = !string.IsNullOrEmpty(row.Cell(16).GetString()) ? DateTime.ParseExact(row.Cell(16).GetString().Substring(0, 10), "dd/MM/yyyy", CultureInfo.InvariantCulture) : null,
                                    //BankName = row.Cell(17).GetString(),
                                    BankName = row.Cell(19).GetString(),
                                    CollectedAmount = row.Cell(18).GetValue<decimal>()
                                });
                            }
                        }
                    }
                }

                //filter only cheuqes

                allChequeDetails = allChequeDetails.Where(c => c.PaymentMethod == PaymentMethods.CHEQUE).ToList();


                string jsonString = JsonConvert.SerializeObject(allChequeDetails, Formatting.Indented);

                string reconciliationFileName = DateTime.Now.ToString("dd-MM-yyyy");

                StreamWriter streamWriter = new StreamWriter(_env.ContentRootPath + _appSettings.ReconciliationFolderPath + reconciliationFileName + ".json");

                streamWriter.WriteLine(jsonString);

                streamWriter.Close();

                TABURevenueRTChequesSummary tABURevenueRTChequesSummary = new TABURevenueRTChequesSummary();
                tABURevenueRTChequesSummary.TotalCount = allChequeDetails.Count();
                tABURevenueRTChequesSummary.TotalOffices = allChequeDetails.Select(c => c.RTOffice).Distinct().Count();
                tABURevenueRTChequesSummary.TotalProcedures = allChequeDetails.Select(c => c.ProcedureNumber + "/" + c.ProcedureType).Distinct().Count();
                tABURevenueRTChequesSummary.TotalAmount = allChequeDetails.Sum(c => c.CollectedAmount);

                _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML("\\FinanceReconciliation\\TABURevenueRTReadingResult.html"), CacheServiceHelper.ObjectsContants.FINANCE_RECONCILIATION, tABURevenueRTChequesSummary);

            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error processing files: " + ex.Message);
            }
        }

        return Ok(_uIContent);
    }

    private ExcelSheetValidationResult ValidateRTDepositSheet(ExcelsheetUploaderContainer excelsheetUploaderContainer, ApplicationUIManager applicationUIManager)
    {
        ExcelSheetValidationResult excelSheetValidationResult = new ExcelSheetValidationResult();
        excelSheetValidationResult.IsValid = true;
        string html = string.Empty;

        string datePattern = @"^(0[1-9]|[12][0-9]|3[01])-(0[1-9]|1[0-2])-\d{4}$";
        string decimalPattern = @"^\d+(\.\d+)?$";


        foreach (var file in excelsheetUploaderContainer.Files)
        {
            using (var stream = new MemoryStream())
            {
                file.CopyTo(stream);
                using (var workbook = new XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheet(1); // First sheet
                    var rows = worksheet.RangeUsed().RowsUsed(); // Get used rows
                    int rowNumber = 2;
                    foreach (var row in rows.Skip(1)) // Skip header row
                    {
                        if (string.IsNullOrWhiteSpace(row.Cell(6).GetString()))
                            html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "BANK_NAME_IS_REQUIRED")}") + "</p>";

                        if (string.IsNullOrWhiteSpace(row.Cell(4).GetString()))
                            html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "CHEQUE_NUMBER_IS_REQUIRED")}") + "</p>";

                        if (string.IsNullOrWhiteSpace(row.Cell(1).GetString()))
                            html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "OFFICE_NAME_IS_REQUIRED")}") + "</p>";

                        if (!Regex.IsMatch(row.Cell(3).GetString(), decimalPattern))
                            html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "CHEQUE_AMOUNT_MUST_BE_ABOVE_ZERO")}") + "</p>";

                        if (!Regex.IsMatch(row.Cell(2).GetString(), datePattern))
                            html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "CHEQUE_DATE_IS_NOT_VALID")}") + "</p>";

                        rowNumber++;
                    }
                }
            }
        }

        if (!string.IsNullOrEmpty(html))
        {
            excelSheetValidationResult.IsValid = false;
        }

        string errorPanelHTML = applicationUIManager.LoadHTML("\\ApplicationCommonComponents\\CommonErrorPanel.html");

        excelSheetValidationResult.ValidationResultHTML = errorPanelHTML.Replace("[ERROR_LIST]", html);

        return excelSheetValidationResult;
    }

    private ExcelSheetValidationResult ValidateTabuRevenueSheet(ExcelsheetUploaderContainer excelsheetUploaderContainer, ApplicationUIManager applicationUIManager)
    {
        ExcelSheetValidationResult excelSheetValidationResult = new ExcelSheetValidationResult();
        excelSheetValidationResult.IsValid = true;
        string html = string.Empty;

        string datePattern = @"^(0[1-9]|[12][0-9]|3[01])/(0[1-9]|1[0-2])/\d{4}$";
        string decimalPattern = @"^\d+(\.\d+)?$";


        foreach (var file in excelsheetUploaderContainer.Files)
        {
            using (var stream = new MemoryStream())
            {
                file.CopyTo(stream);
                using (var workbook = new XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheet(1); // First sheet
                    var rows = worksheet.RangeUsed().RowsUsed(); // Get used rows
                    int rowNumber = 2;
                    foreach (var row in rows.Skip(1)) // Skip header row
                    {
                        if (!string.IsNullOrWhiteSpace(row.Cell(14).GetString()) && row.Cell(14).GetString() == PaymentMethods.CHEQUE)
                        {
                            //procedure type
                            if (string.IsNullOrWhiteSpace(row.Cell(6).GetString()))
                                html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "PROC_TYPE_IS_REQUIRED")}") + "</p>";
                            //procedure number
                            if (string.IsNullOrWhiteSpace(row.Cell(4).GetString()))
                                html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "PROC_NUMBER_IS_REQUIRED")}") + "</p>";
                            //procedure year
                            if (string.IsNullOrWhiteSpace(row.Cell(5).GetString()))
                                html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "PROC_YEAR_IS_REQUIRED")}") + "</p>";

                            //bene name
                            if (string.IsNullOrWhiteSpace(row.Cell(10).GetString()))
                                html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "BENE_NAME_IS_REQUIRED")}") + "</p>";

                            //rt office
                            if (string.IsNullOrWhiteSpace(row.Cell(9).GetString()))
                                html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "OFFICE_NAME_IS_REQUIRED")}") + "</p>";

                            //receipt number
                            if (string.IsNullOrWhiteSpace(row.Cell(1).GetString()))
                                html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "RECEIPT_NUMBER_IS_REQUIRED")}") + "</p>";

                            //receipt year
                            if (string.IsNullOrWhiteSpace(row.Cell(2).GetString()))
                                html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "RECEIPT_YEAR_NAME_IS_REQUIRED")}") + "</p>";

                            //Payment Mehthod
                            if (string.IsNullOrWhiteSpace(row.Cell(14).GetString()))
                                html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "PAYMENT_METHOD_IS_REQUIRED")}") + "</p>";

                            //Collected Amount
                            if (!Regex.IsMatch(row.Cell(18).GetString(), decimalPattern))
                                html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "CHEQUE_AMOUNT_MUST_BE_ABOVE_ZERO")}") + "</p>";

                            //Receipt Amount
                            if (!Regex.IsMatch(row.Cell(8).GetString(), decimalPattern))
                                html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "RECEIPT_AMOUNT_MUST_BE_ABOVE_ZERO")}") + "</p>";
                            //Cheque Date
                            if (!Regex.IsMatch(row.Cell(16).GetString().Length >= 10 ? row.Cell(16).GetString().Substring(0, 10) : row.Cell(16).GetString(), datePattern))
                                html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "CHEQUE_DATE_IS_NOT_VALID")}") + "</p>";
                            //Receipt Date
                            if (!Regex.IsMatch(row.Cell(7).GetString().Length >= 10 ? row.Cell(7).GetString().Substring(0, 10) : row.Cell(7).GetString(), datePattern))
                                html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "RECEIPT_DATE_IS_NOT_VALID")}") + "</p>";

                            //cheque number
                            if (string.IsNullOrWhiteSpace(row.Cell(15).GetString()))
                                html += "<p>" + ($"{applicationUIManager.GetLabelValue("FinanceRecon", "ROW")} {rowNumber}: {applicationUIManager.GetLabelValue("FinanceRecon", "CHEQUE_NUMBER_IS_REQUIRED")}") + "</p>";
                        }

                        rowNumber++;
                    }
                }
            }
        }

        if (!string.IsNullOrEmpty(html))
        {
            excelSheetValidationResult.IsValid = false;
        }

        string errorPanelHTML = applicationUIManager.LoadHTML("\\ApplicationCommonComponents\\CommonErrorPanel.html");

        excelSheetValidationResult.ValidationResultHTML = errorPanelHTML.Replace("[ERROR_LIST]", html);

        return excelSheetValidationResult;
    }

    [HttpPost("UploadOfficesRevenueRT")]
    public IActionResult UploadOfficesRevenueRT([FromForm] ExcelsheetUploaderContainer request)
    {

        ExcelSheetValidationResult excelSheetValidationResult = new ExcelSheetValidationResult();

        if (request.Files == null || request.Files.Count == 0)
        {
            _uIContent.HTML = _applicationUIManager.GetLabelValue("FinanceRecon", "NO_FILE_UPLOADED");
        }

        excelSheetValidationResult = ValidateRTDepositSheet(request, _applicationUIManager);

        if (!excelSheetValidationResult.IsValid)
        {
            _uIContent.HTML = excelSheetValidationResult.ValidationResultHTML;
        }
        else
        {
            var allChequeDetails = new List<OfficeRevenueRTCheques>();

            try
            {
                foreach (var file in request.Files)
                {
                    using (var stream = new MemoryStream())
                    {
                        file.CopyTo(stream);
                        using (var workbook = new XLWorkbook(stream))
                        {
                            var worksheet = workbook.Worksheet(1); // First sheet
                            var rows = worksheet.RangeUsed().RowsUsed(); // Get used rows

                            foreach (var row in rows.Skip(1)) // Skip header row
                            {
                                allChequeDetails.Add(new OfficeRevenueRTCheques
                                {
                                    RTOffice = row.Cell(1).GetString(),
                                    ChequeNumber = row.Cell(4).GetString(),
                                    ChequeDate = !string.IsNullOrEmpty(row.Cell(2).GetString()) ? DateTime.ParseExact(row.Cell(2).GetString().Substring(0, 10), "dd-MM-yyyy", CultureInfo.InvariantCulture) : null,
                                    BankName = row.Cell(6).GetString(),
                                    CollectedAmount = row.Cell(3).GetValue<decimal>()
                                });
                            }
                        }
                    }
                }

                //filter only cheuqes


                TABURevenueRTChequesSummary tABURevenueRTChequesSummary = new TABURevenueRTChequesSummary();
                tABURevenueRTChequesSummary.TotalCount = allChequeDetails.Count();
                tABURevenueRTChequesSummary.TotalOffices = allChequeDetails.Select(c => c.RTOffice).Distinct().Count();
                tABURevenueRTChequesSummary.TotalCheques = allChequeDetails.Select(c => c.ChequeNumber + "/" + c.CollectedAmount).Distinct().Count();
                tABURevenueRTChequesSummary.TotalAmount = allChequeDetails.Sum(c => c.CollectedAmount);

                _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML("\\FinanceReconciliation\\OfficeRevenueRTReadingResult.html"), CacheServiceHelper.ObjectsContants.FINANCE_RECONCILIATION, tABURevenueRTChequesSummary);

                string reconciliationFileName = DateTime.Now.ToString("dd-MM-yyyy");

                StreamReader streamReader = new StreamReader(_env.ContentRootPath + _appSettings.ReconciliationFolderPath + reconciliationFileName + ".json");

                string readJson = streamReader.ReadToEnd();

                List<TABURevenueRTCheques> tABURevenueRTCheques = JsonConvert.DeserializeObject<List<TABURevenueRTCheques>>(readJson);

                ChequeReconciliationResult chequeReconciliationResult = new ReconciliationEngine().ReconcileCheques(tABURevenueRTCheques, allChequeDetails);

                ReconciliationResultSummary reconciliationResultSummary = new ReconciliationResultSummary();

                reconciliationResultSummary.TotalReconciledLegacy = chequeReconciliationResult.CompletelyReconciled.Count();
                reconciliationResultSummary.ReconciledLegacyAmount = chequeReconciliationResult.CompletelyReconciled.Sum(x => x.Key.CollectedAmount);

                reconciliationResultSummary.TotalNotReconciledLegacy = chequeReconciliationResult.NotReconciledLegacy.Count();

                reconciliationResultSummary.TotalNotReconciledOffice = chequeReconciliationResult.NotReconciledDeposited.Count();

                reconciliationResultSummary.PartiallyReconciled = chequeReconciliationResult.PartiallyReconciled.Count();

                reconciliationResultSummary.NotReconciledAmount = chequeReconciliationResult.PartiallyReconciled.Sum(c => c.Value.Sum(k => k.CollectedAmount) - c.Key.CollectedAmount) +
                chequeReconciliationResult.NotReconciledLegacy.Sum(c => c.CollectedAmount) + chequeReconciliationResult.NotReconciledDeposited.Sum(c => c.CollectedAmount);


                reconciliationResultSummary.NotReconciledLegacy = chequeReconciliationResult.NotReconciledLegacy;

                reconciliationResultSummary.NotReconciledDeposited = chequeReconciliationResult.NotReconciledDeposited;

                _uIContent.HTML += _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML("\\FinanceReconciliation\\ReconciliationResultSummary.html"), CacheServiceHelper.ObjectsContants.FINANCE_RECONCILIATION, reconciliationResultSummary);


                BaseEntityList baseEntityList = new BaseEntityList();
                if (reconciliationResultSummary.NotReconciledDeposited.Count > 0)
                {
                    baseEntityList.List = new List<BaseEntity>();
                    baseEntityList.List.AddRange(reconciliationResultSummary.NotReconciledDeposited);

                    _uIContent.HTML += _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML("\\FinanceReconciliation\\NotReconciledDeposited.html"), CacheServiceHelper.ObjectsContants.FINANCE_RECONCILIATION, baseEntityList);
                }

                if (chequeReconciliationResult.PartiallyReconciled.Count > 0)
                {

                    baseEntityList.List = new List<BaseEntity>();

                    foreach (var partial in chequeReconciliationResult.PartiallyReconciled)
                    {
                        baseEntityList.List.Add(new NotReconciledOffice
                        {
                            BankName = partial.Key.BankName,
                            ChequeDate = partial.Key.ChequeDate,
                            CollectedAmount = partial.Key.CollectedAmount,
                            ChequeNumber = partial.Key.ChequeNumber,
                            DifferenceAmount = partial.Value.Sum(x => x.CollectedAmount) - partial.Key.CollectedAmount,
                            RTOffice = partial.Key.RTOffice,
                            Procedures = string.Join(",   ", partial.Value.Select(proc => string.Format("{0} - {1}", proc.ProcedureType, proc.ProcedureNumber)))
                        });
                    }

                    _uIContent.HTML += _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML("\\FinanceReconciliation\\PartiallyReconciledDeposited.html"), CacheServiceHelper.ObjectsContants.FINANCE_RECONCILIATION, baseEntityList);
                }

                if (reconciliationResultSummary.NotReconciledLegacy.Count > 0)
                {

                    baseEntityList = new BaseEntityList();
                    baseEntityList.List = new List<BaseEntity>();
                    baseEntityList.List.AddRange(reconciliationResultSummary.NotReconciledLegacy);

                    _uIContent.HTML += _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML("\\FinanceReconciliation\\NotReconciledLegacy.html"), CacheServiceHelper.ObjectsContants.FINANCE_RECONCILIATION, baseEntityList);
                }



            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error processing files: " + ex.Message);
            }
        }


        return Ok(_uIContent);
    }
}
