using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.API.DecisionEngine.BaseClasses;
using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.API.UIBuilders;
using System.Data;

namespace EmployeeCoPilot.API.DecisionEngine.TrustAccount
{
    public class NewProjectDecision : IDecisionMaker
    {
        private readonly AppSettings _appSettings;
        private readonly IWebHostEnvironment _env;
        private readonly CacheService _cacheService;

        public NewProjectDecision(AppSettings appSettings, IWebHostEnvironment env, CacheService cacheService)
        {
            _appSettings = appSettings;
            _env = env;
            _cacheService = cacheService;
        }

        public string MakeDecision(DecisionDefinition decisionDefinition, DataTable dataTable)
        {
            HTMLTemplatesEngine hTMLTemplatesEngine = new HTMLTemplatesEngine(_appSettings, _env, _cacheService);


            string html = hTMLTemplatesEngine.GetHtmlTemplate(decisionDefinition.DecisionHTMLTemplatePath);

            DataTable dicisionTable = new DataTable();
            dicisionTable.Columns.Add("TOTAL_PROJECT_COUNT", typeof(int));
            dicisionTable.Columns.Add("TOTAL_AFFECTED_PROJECT_COUNT", typeof(int));
            dicisionTable.Columns.Add("SOLVENCY", typeof(double));
            dicisionTable.Columns.Add("RECOMMENDATION", typeof(string));
            dicisionTable.Columns.Add("BANK_GUARANTEE", typeof(double));

            decimal totalProjectCount = dataTable.Rows.Count;
            decimal totalAffectedProjectCount = dataTable.AsEnumerable()
                             .Count(row => row.Field<decimal>("amount_to_complete_project") < 0);

            decimal totalAmountToCompleteAllProjects = dataTable.AsEnumerable()
                             .Sum(row => row.Field<decimal>("remaining_construction"));

            decimal totalSolvency = dataTable.AsEnumerable()
                             .Sum(row => row.Field<decimal>("amount_to_complete_project"));


            decimal solvencyPercenatge = Math.Round(totalSolvency / totalAmountToCompleteAllProjects * 100, 2);

            string decisionResult = string.Empty;

            int requiredBankGuaranteeDecision = 30;

            if (solvencyPercenatge < 80)
            {
                decisionResult = hTMLTemplatesEngine.GetLabelValue("CONDITIONAL_ACCEPTED_DECISION");
            }
            else
            {
                decisionResult = hTMLTemplatesEngine.GetLabelValue("ACCEPTED_DECISION");

                requiredBankGuaranteeDecision = 30;

                if (totalProjectCount > 3 && totalProjectCount < 10)
                {
                    requiredBankGuaranteeDecision = 20;
                }
                else if (totalProjectCount >= 10)
                {
                    if (solvencyPercenatge >= 80 & solvencyPercenatge < 90)
                    {
                        requiredBankGuaranteeDecision = 20;
                    }
                    else if (solvencyPercenatge >= 90 & solvencyPercenatge < 100)
                    {
                        requiredBankGuaranteeDecision = 15;
                    }
                    else
                    {
                        requiredBankGuaranteeDecision = 10;
                    }
                }
            }
            
            dicisionTable.Rows.Add(totalProjectCount, totalAffectedProjectCount, solvencyPercenatge, decisionResult, requiredBankGuaranteeDecision);

            html = hTMLTemplatesEngine.BindHTMLData(html, dicisionTable);

            return html;

        }
    }
}
