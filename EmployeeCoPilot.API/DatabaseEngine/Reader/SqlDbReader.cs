using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.Cache;
using Microsoft.Data.SqlClient;
using System.Data;


namespace EmployeeCoPilot.API.DatabaseEngine.Reader
{
    public class SqlDbReader : IDbReader
    {
        private readonly CacheService _cacheService;
        private string connectionString = "";

        public SqlDbReader(CacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public DataTable GetTabularData(string script, int operatingUserAccountId)
        {
            var configuration = new ConfigurationBuilder()
              .SetBasePath(Directory.GetCurrentDirectory()) // Set to the path where appsettings.json resides
              .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
              .Build();

            connectionString = configuration.GetConnectionString("DefaultConnection")!;

            using (var con = new SqlConnection(connectionString))
            {
                var dataTable = new DataTable();
                try
                {
                    con.Open();
                    using (var cmd = new SqlCommand(script, con))
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dataTable);
                    }
                }
                catch (Exception ex)
                {
                    new UIHelpers(_cacheService).CreateExceptionLog(ex, UIHelpers.FunctionalityCodes.EXECUTING_ORDER, operatingUserAccountId);
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }
                    Console.WriteLine("SQL connection closed");
                }
                return dataTable;
            }
        }
    }
}
