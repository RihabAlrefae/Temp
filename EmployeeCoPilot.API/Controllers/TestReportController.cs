using DocumentFormat.OpenXml.Vml.Spreadsheet;
using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace EmployeeCoPilot.API.Controllers
{

    [ApiController]
    [Route("[controller]/[action]")]
    public class TestReportController : BaseApiController
    {
        private readonly HTMLTemplatesEngine _hTMLTemplatesEngine;
        public TestReportController(ApplicationUIManager applicationUIManager,
            UIContent uIContent,
            CacheService cacheService,
            HTMLTemplatesEngine hTMLTemplatesEngine) : base(applicationUIManager, uIContent, cacheService)
        {
            _hTMLTemplatesEngine = hTMLTemplatesEngine;
        }

        [HttpPost(Name = "GetTestReport")]
        public IActionResult GetTestReport(UIRenderContainer uIRenderContainer)
        {
            //string html = _hTMLTemplatesEngine.GetHtmlTemplate("\\TestReport\\Test.html");

            ////var data = GenerateRandomProducts(1000);

            //var cardBuilder = new CardBuilderRequest()
            //{
            //    CardCode = "InspectionCompletedVisit", //"DepositStatement", "TABURevenueAnalysis"
            //    OperatingUserAccount = CurrentUserAccount,
            //    FiltersData = new List<CardFilter>()
            //};

            ////html = _hTMLTemplatesEngine.BindHTMLData(html, data);
            //var hTMLBuilderResponse = _hTMLTemplatesEngine.BuildHTMLByCode(cardBuilder);

            //_uIContent.HTML = hTMLBuilderResponse.BarChartCardBuilderResponse.CardHTML;

            // PDF
            string htmlTemplatesPath = "\\PDFTemplates\\Layouts";

            StreamReader streamReader = new StreamReader("D:\\Bonobo GIT\\Repos\\EmployeeCoPilot.git\\EmployeeCoPilot.API" + htmlTemplatesPath + "\\" + "A4Layout.js");
            string html = streamReader.ReadToEnd();
            streamReader.Close();

            _uIContent.HTML = html;

            return Ok(_uIContent);
        }

        [HttpPost(Name = "GetTestPDFReport")]
        public IActionResult GetTestPDFReport(UIRenderContainer uIRenderContainer)
        {
            string htmlTemplatesPath = "\\PDFTemplates\\Layouts";

            StreamReader streamReader = new StreamReader("D:\\Bonobo GIT\\Repos\\EmployeeCoPilot.git\\EmployeeCoPilot.API" + htmlTemplatesPath + "\\" + "A4Layout.text");
            string html = streamReader.ReadToEnd();
            streamReader.Close();

            _uIContent.HTML = html;


            return Ok(_uIContent);
        }


        public static DataTable GenerateRandomProducts(int count)
        {
            DataTable productsTable = new DataTable("Products");
            productsTable.Columns.Add("ProductID", typeof(int));
            productsTable.Columns.Add("ProductName", typeof(string));
            productsTable.Columns.Add("UnitPrice", typeof(decimal));
            productsTable.Columns.Add("Quantity", typeof(int));
            productsTable.Columns.Add("TotalAmount", typeof(decimal));
            productsTable.Columns.Add("Category", typeof(string));

            Random rand = new Random();
            string[] productNames = { "Laptop", "Smartphone", "Headphones", "Monitor", "Webcam", "Mouse", "Keyboard", "External Drive", "Printer", "Speaker" };
            string[] categories = { "Electronics", "Peripherals", "Storage", "Audio", "Office" };
            string[] adjectives = { "Pro", "Ultra", "Mini", "Smart", "Gaming", "Compact", "Wireless", "Ergonomic", "High-Def", "Portable" };

            for (int i = 0; i < count; i++)
            {
                int productId = 1000 + i;
                string productName = $"{adjectives[rand.Next(adjectives.Length)]} {productNames[rand.Next(productNames.Length)]}";
                decimal unitPrice = Math.Round((decimal)(rand.NextDouble() * 1000) + 50, 2); // Price between 50 and 1050
                int quantity = rand.Next(1, 11); // Quantity between 1 and 10
                decimal totalAmount = unitPrice * quantity;
                string category = categories[rand.Next(categories.Length)];

                // Introduce a negative total amount for testing purposes occasionally
                if (rand.Next(0, 100) < 5) // 5% chance of negative total
                {
                    totalAmount = -Math.Abs(totalAmount);
                }

                productsTable.Rows.Add(productId, productName, unitPrice, quantity, totalAmount, category);
            }

            return productsTable;
        }
    }
}
