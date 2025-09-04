using EmployeeCoPilot.API.Controllers;
using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.DataAccess.Models;
using System.Data;

namespace EmployeeCoPilot.API.DatabaseEngine
{
    public class ChartUIBuilderEngine
    {

        private readonly AppSettings _appSettings;

        private readonly IWebHostEnvironment _env;
        public ChartUIBuilderEngine(AppSettings appSettings, IWebHostEnvironment env)
        {
            _appSettings = appSettings;
            _env = env;
        }
        public ChartUIBuilderResponse BuildChartUI(string queryCode, DataTable dataTable)
        {
            ChartUIBuilderResponse chartUIBuilderResponse = new ChartUIBuilderResponse();

            Query query = new DBQueryBuilder(_appSettings, _env).ReadQueryConfiguration(queryCode);

            chartUIBuilderResponse.ChartRendererOptions = new ChartRenderer();
            chartUIBuilderResponse.ChartRendererOptions.ChartType = query.DefaultChartType;
            chartUIBuilderResponse.ChartRendererOptions.Columns = new List<string>();
            chartUIBuilderResponse.ChartRendererOptions.Data = new Dictionary<string, List<float>>();

            //Add the x-axis columns
            foreach (DataRow row in dataTable.Rows)
            {
                chartUIBuilderResponse.ChartRendererOptions.Columns.Add(row[0].ToString());
            }

            //add the y-values
            for (int columnIndex = 1; columnIndex < dataTable.Columns.Count; columnIndex++)
            {
                List<float> values = new List<float>();
                foreach (DataRow row in dataTable.Rows)
                {
                    values.Add(float.Parse(row[columnIndex].ToString()));
                }
                chartUIBuilderResponse.ChartRendererOptions.Data.Add("DataSet" + columnIndex.ToString(), values);
            }
            return chartUIBuilderResponse;
        }
    }
}
